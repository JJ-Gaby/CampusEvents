using System.Collections.Concurrent;
using System.Net;
using CampusEvents.Models;
using CampusEvents.Data;
using CampusEvents.Services;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Threading.RateLimiting;

namespace CampusEvents.Tests;

public partial class OrganizerEventHttpTests
{
    [Fact]
    public async Task Hardening_RuntimePrincipal_AllowsRegistrationButNotSchemaChanges()
    {
        await using var database = await IsolatedSqlServerDatabase.CreateAsync();
        int eventId;
        await using (var setup = database.CreateContext())
        {
            var owner = new ApplicationUser { Id = "runtime-owner", DisplayName = "Fictional Owner" };
            var participant = new ApplicationUser { Id = "runtime-participant", DisplayName = "Fictional Participant" };
            var start = FixedClock().GetLocalNow().DateTime.AddDays(1);
            var item = new Event { Title = "Runtime permissions", Description = "Fictional fixture", Location = "Library",
                Organizer = owner, Category = new Category { Name = "Runtime Category" }, Capacity = 2,
                Status = EventStatus.Published, StartDateTime = start, EndDateTime = start.AddHours(1), CreatedAt = start.AddDays(-1) };
            setup.Users.Add(participant);
            setup.Events.Add(item);
            await setup.SaveChangesAsync();
            eventId = item.Id;
            await setup.Database.ExecuteSqlRawAsync("CREATE USER CemsRuntimeFixture WITHOUT LOGIN;");
            foreach (var table in new[] { "Events", "Categories", "Registrations", "AspNetUsers", "AspNetRoles",
                "AspNetUserRoles", "AspNetUserClaims", "AspNetRoleClaims", "AspNetUserLogins", "AspNetUserTokens" })
            {
                var permissionSql = string.Concat("GRANT SELECT, INSERT, UPDATE, DELETE ON dbo.[", table, "] TO CemsRuntimeFixture;");
                await setup.Database.ExecuteSqlRawAsync(permissionSql);
            }
        }
        await using var connection = new SqlConnection(database.ConnectionString);
        await connection.OpenAsync();
        await using var changeUser = connection.CreateCommand();
        changeUser.CommandText = "EXECUTE AS USER = 'CemsRuntimeFixture';";
        await changeUser.ExecuteNonQueryAsync();
        try
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlServer(connection).Options;
            await using var runtime = new ApplicationDbContext(options);
            Assert.Equal(RegistrationAttemptStatus.Success,
                await new RegistrationService(runtime, FixedClock()).TryRegisterAsync("runtime-participant", eventId));
            var denied = await Assert.ThrowsAsync<SqlException>(() => runtime.Database.ExecuteSqlRawAsync(
                "ALTER TABLE dbo.Events ADD ForbiddenFixtureColumn int NULL;"));
            Assert.Contains(denied.Number, new[] { 229, 15151, 1088 });
        }
        finally
        {
            changeUser.CommandText = "REVERT;";
            await changeUser.ExecuteNonQueryAsync();
        }
        await using var verify = database.CreateContext();
        Assert.Equal(1, await verify.Registrations.CountAsync(r => r.EventId == eventId));
    }

    private sealed class LogCapture : ILoggerProvider
    {
        public ConcurrentQueue<(string Category, string Message)> Entries { get; } = new();
        public ILogger CreateLogger(string categoryName) => new CaptureLogger(categoryName, Entries);
        public void Dispose() { }
        private sealed class CaptureLogger(string category, ConcurrentQueue<(string, string)> entries) : ILogger
        {
            public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
            public bool IsEnabled(LogLevel level) => true;
            public void Log<TState>(LogLevel level, EventId id, TState state, Exception? exception,
                Func<TState, Exception?, string> formatter) => entries.Enqueue((category, formatter(state, exception)));
        }
    }

    private sealed class TestRequestSetup : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
        {
            app.Use(async (context, continuation) =>
            {
                if (context.Request.Headers.TryGetValue("X-Test-IP", out var ip))
                    context.Connection.RemoteIpAddress = IPAddress.Parse(ip.ToString());
                await continuation();
            });
            next(app);
        };
    }

    private sealed class TestFault : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            if (context.HttpContext.Request.Query.ContainsKey("testFault") &&
                context.ActionDescriptor.RouteValues["controller"] == "Home" &&
                context.ActionDescriptor.RouteValues["action"] == "Index")
                throw new InvalidOperationException("FictionalSecretExceptionSentinel");
            await next();
        }
    }

    private static WebApplicationFactory<Program> DiagnosticHost(IsolatedSqlServerDatabase database,
        LogCapture logs, bool shortWindow = false)
    {
        return CreateHost(database, FixedClock()).WithWebHostBuilder(builder =>
        {
            builder.ConfigureLogging(logging => logging.ClearProviders().AddProvider(logs)
                .AddFilter("Microsoft.AspNetCore.HttpLogging.HttpLoggingMiddleware", LogLevel.Information));
            builder.ConfigureTestServices(services =>
            {
                services.AddSingleton<IStartupFilter, TestRequestSetup>();
                services.Configure<MvcOptions>(options => options.Filters.Add(new TestFault()));
                if (shortWindow)
                    services.AddSingleton<IOptions<RateLimiterOptions>>(provider =>
                    {
                        var original = new RateLimiterOptions();
                        foreach (var configure in provider.GetServices<IConfigureOptions<RateLimiterOptions>>())
                            configure.Configure(original);
                        var shortened = new RateLimiterOptions
                        { RejectionStatusCode = original.RejectionStatusCode, OnRejected = original.OnRejected };
                        shortened.AddPolicy("account-post", context => RateLimitPartition.GetFixedWindowLimiter(
                            $"{context.Request.Path}:{context.Connection.RemoteIpAddress}", _ => new FixedWindowRateLimiterOptions
                            { PermitLimit = 2, Window = TimeSpan.FromSeconds(2), QueueLimit = 0, AutoReplenishment = true }));
                        return Options.Create(shortened);
                    });
            });
        });
    }

    [Fact]
    public async Task Hardening_AccountBudget_IsSeparateRecoversAndRejectsWithoutCreatingUser()
    {
        await using var database = await IsolatedSqlServerDatabase.CreateAsync();
        using var host = DiagnosticHost(database, new LogCapture(), true);
        using var client = Browser(host);
        var token = await FormTokenAsync(client, "/Account/Register");
        var empty = new Dictionary<string, string> { ["__RequestVerificationToken"] = token };
        Assert.Equal(HttpStatusCode.OK, (await SendFormAsync(client, "/Account/Register", empty)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await SendFormAsync(client, "/Account/Register", empty)).StatusCode);
        var full = new Dictionary<string, string>(empty)
        {
            ["DisplayName"] = "Fictional Budget User", ["Email"] = "budget-rejected@example.test",
            ["Password"] = Password, ["ConfirmPassword"] = Password
        };
        using var rejected = await SendFormAsync(client, "/Account/Register", full);
        Assert.Equal(HttpStatusCode.TooManyRequests, rejected.StatusCode);
        Assert.Contains("Too many attempts", await rejected.Content.ReadAsStringAsync());
        Assert.NotNull(rejected.Headers.RetryAfter);
        await using (var verify = database.CreateContext())
            Assert.False(await verify.Users.AnyAsync(u => u.Email == full["Email"]));
        var loginToken = await FormTokenAsync(client, "/Account/Login");
        Assert.Equal(HttpStatusCode.OK, (await SendFormAsync(client, "/Account/Login",
            new() { ["__RequestVerificationToken"] = loginToken })).StatusCode);
        client.DefaultRequestHeaders.Add("X-Test-IP", "192.0.2.17");
        Assert.Equal(HttpStatusCode.OK, (await SendFormAsync(client, "/Account/Register", empty)).StatusCode);
        client.DefaultRequestHeaders.Remove("X-Test-IP");
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        HttpStatusCode status;
        do
        {
            await Task.Delay(100, timeout.Token);
            status = (await SendFormAsync(client, "/Account/Register", empty)).StatusCode;
        } while (status == HttpStatusCode.TooManyRequests && !timeout.IsCancellationRequested);
        Assert.Equal(HttpStatusCode.OK, status);
    }

    [Fact]
    public async Task Hardening_HttpMetadata_RecordsGet429And500WithoutSensitiveValues()
    {
        await using var database = await IsolatedSqlServerDatabase.CreateAsync();
        var capture = new LogCapture();
        using var host = DiagnosticHost(database, capture);
        using var client = Browser(host);
        await client.GetAsync("/Events?search=FictionalQuerySecret");
        var token = await FormTokenAsync(client, "/Account/Login");
        client.DefaultRequestHeaders.Add("Cookie", "FictionalCookie=FictionalCookieSecret");
        var fields = new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token, ["Email"] = "fictional-identity@example.test",
            ["Password"] = "FictionalPasswordSecret1!"
        };
        for (var attempt = 0; attempt < 5; attempt++)
            Assert.Equal(HttpStatusCode.OK, (await SendFormAsync(client, "/Account/Login", fields)).StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, (await SendFormAsync(client, "/Account/Login", fields)).StatusCode);
        using var fault = await client.GetAsync("/Home/Index?testFault=FictionalQuerySecret");
        Assert.Equal(HttpStatusCode.InternalServerError, fault.StatusCode);
        var html = await fault.Content.ReadAsStringAsync();
        Assert.Contains("Something went wrong", html);
        Assert.Contains("Return to Events", html);
        Assert.DoesNotContain("FictionalSecretExceptionSentinel", html);
        Assert.DoesNotContain("StackTrace", html);
        Assert.Contains("no-store", fault.Headers.CacheControl!.ToString());
        var messages = capture.Entries.Where(e => e.Category == "Microsoft.AspNetCore.HttpLogging.HttpLoggingMiddleware")
            .Select(e => e.Message).ToArray();
        Assert.NotEmpty(messages);
        Assert.Contains(messages, m => m.Contains("GET") && m.Contains("/Events") && m.Contains("200") && m.Contains("Duration"));
        Assert.Contains(messages, m => m.Contains("POST") && m.Contains("/Account/Login") && m.Contains("429") && m.Contains("Duration"));
        Assert.Contains(messages, m => m.Contains("500") && m.Contains("Duration"));
        var joined = string.Join("\n", messages);
        foreach (var secret in new[] { token, "FictionalQuerySecret", "FictionalCookieSecret", fields["Password"], fields["Email"], database.ConnectionString })
            Assert.DoesNotContain(secret, joined);
    }

    [Fact]
    public async Task Hardening_SecurityEvents_ResolveActorAndExcludeContactsAndCredentials()
    {
        await using var database = await IsolatedSqlServerDatabase.CreateAsync();
        var capture = new LogCapture();
        using var host = DiagnosticHost(database, capture);
        var (ownerId, otherId) = await AccountsAsync(host);
        var category = await CategoryAsync(database);
        var id = await EventAsync(database, category, otherId, "Fictional Protected Roster", EventStatus.Published);
        using var ordinary = Browser(host);
        await SignInAsync(ordinary, OwnerEmail);
        Assert.Equal(HttpStatusCode.NotFound, (await ordinary.GetAsync($"/Events/Registrations/{id}")).StatusCode);
        await GrantAdministratorAsync(host, OwnerEmail);
        using var admin = Browser(host);
        await SignInAsync(admin, OwnerEmail);
        string participantId;
        await using (var db = database.CreateContext())
            participantId = await db.Users.Where(u => u.Email == ParticipantEmail).Select(u => u.Id).SingleAsync();
        var fields = new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = await FormTokenAsync(admin, "/AdminUsers"),
            ["actorId"] = "ForgedActorSentinel"
        };
        await SendFormAsync(admin, $"/AdminUsers/GrantOrganizer/{participantId}", fields);
        await SendFormAsync(admin, $"/AdminUsers/GrantOrganizer/{participantId}", fields);
        var events = capture.Entries.Where(e => e.Message.StartsWith("Security action")).Select(e => e.Message).ToArray();
        Assert.Contains(events, e => e.Contains("RosterRead") && e.Contains("NotFoundOrForbidden"));
        Assert.Single(events, e => e.Contains("OrganizerGrant") && e.Contains("Succeeded"));
        Assert.Contains(events, e => e.Contains("RejectedAlreadyAssigned"));
        Assert.All(events, e => { Assert.Contains(ownerId, e); Assert.Contains("trace", e); Assert.Contains("at", e); });
        foreach (var value in new[] { OwnerEmail, OtherEmail, ParticipantEmail, Password, fields["__RequestVerificationToken"], "ForgedActorSentinel", database.ConnectionString })
            Assert.DoesNotContain(value, string.Join("\n", events));
        Assert.Equal(EventStatus.Published, (await ReadEventAsync(database, id)).Status);
    }

    [Fact]
    public async Task Hardening_AdminCategoryGuard_DeniesParticipantAndAllowsAdministrator()
    {
        await using var database = await IsolatedSqlServerDatabase.CreateAsync();
        using var host = CreateHost(database, FixedClock());
        await AccountsAsync(host);
        using var participant = Browser(host);
        await SignInAsync(participant, ParticipantEmail);
        Assert.Equal("/Account/AccessDenied", Location(await participant.GetAsync("/AdminCategories")).AbsolutePath);
        await GrantAdministratorAsync(host, OwnerEmail);
        using var admin = Browser(host);
        await SignInAsync(admin, OwnerEmail);
        Assert.Equal(HttpStatusCode.OK, (await admin.GetAsync("/AdminCategories")).StatusCode);
        await using var verify = database.CreateContext();
        Assert.Empty(await verify.Categories.ToListAsync());
    }
}
