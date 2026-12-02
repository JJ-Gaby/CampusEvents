using System.Data.Common;
using System.Net;
using CampusEvents.Data;
using CampusEvents.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CampusEvents.Tests;

public partial class OrganizerEventHttpTests
{
    private sealed class EventGate : DbCommandInterceptor
    {
        private int _arrivals;
        public int HolderSession { get; private set; }
        public TaskCompletionSource Held { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource Attempted { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource Release { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command,
            CommandEventData data, InterceptionResult<DbDataReader> result, CancellationToken cancellationToken = default)
        {
            if (command.CommandText.Contains("UPDLOCK") && Interlocked.Increment(ref _arrivals) == 2)
                Attempted.TrySetResult();
            return new(result);
        }
        public override async ValueTask<DbDataReader> ReaderExecutedAsync(DbCommand command, CommandExecutedEventData data,
            DbDataReader result, CancellationToken cancellationToken = default)
        {
            if (command.CommandText.Contains("UPDLOCK") && !Held.Task.IsCompleted)
            {
                HolderSession = ((SqlConnection)command.Connection!).ServerProcessId;
                Held.TrySetResult();
                await Release.Task.WaitAsync(TimeSpan.FromSeconds(25), cancellationToken);
            }
            return result;
        }
    }

    private static async Task ObserveSqlWaitAsync(IsolatedSqlServerDatabase database, int holder)
    {
        await using var connection = new SqlConnection(database.ConnectionString);
        await connection.OpenAsync();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        while (true)
        {
            await using var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM sys.dm_exec_requests WHERE blocking_session_id=@holder AND wait_type LIKE 'LCK%';";
            command.Parameters.AddWithValue("@holder", holder);
            if (Convert.ToInt32(await command.ExecuteScalarAsync(timeout.Token)) > 0) return;
            await Task.Delay(25, timeout.Token);
        }
    }

    [Theory]
    [InlineData("publish", true)]
    [InlineData("publish", false)]
    [InlineData("organizer-cancel", true)]
    [InlineData("organizer-cancel", false)]
    [InlineData("admin-cancel", true)]
    [InlineData("admin-cancel", false)]
    [InlineData("registration-cancel", true)]
    [InlineData("registration-cancel", false)]
    [InlineData("register-cancel", true)]
    [InlineData("register-cancel", false)]
    public async Task Hardening_ControlledWriters_RecheckLockedState(string pair, bool editOrRegisterFirst)
    {
        await using var database = await IsolatedSqlServerDatabase.CreateAsync();
        var gate = new EventGate();
        var clock = FixedClock();
        using var host = CreateHost(database, clock).WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
            services.RemoveAll<ApplicationDbContext>();
            services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(database.ConnectionString).AddInterceptors(gate));
        }));
        var (ownerId, _) = await AccountsAsync(host);
        await GrantAdministratorAsync(host, OwnerEmail);
        var category = await CategoryAsync(database);
        var id = await EventAsync(database, category, ownerId, "Coordinated Event",
            pair == "publish" ? EventStatus.Draft : EventStatus.Published);
        int registrationId = 0;
        if (pair == "registration-cancel")
        {
            await using var setup = database.CreateContext();
            var userId = await setup.Users.Where(u => u.Email == ParticipantEmail).Select(u => u.Id).SingleAsync();
            var registration = new Registration { EventId = id, UserId = userId, CreatedAt = clock.GetLocalNow().DateTime };
            setup.Registrations.Add(registration);
            await setup.SaveChangesAsync();
            registrationId = registration.Id;
        }
        using var organizer = Browser(host);
        using var participant = Browser(host);
        using var secondOrganizer = Browser(host);
        await SignInAsync(organizer, OwnerEmail);
        await SignInAsync(participant, ParticipantEmail);
        await SignInAsync(secondOrganizer, OwnerEmail);
        var edit = ValidFields(category, await FormTokenAsync(organizer, $"/Events/Edit/{id}"));
        var past = clock.GetLocalNow().DateTime.AddSeconds(-1);
        edit["StartDateTime"] = past.ToString("yyyy-MM-ddTHH:mm:ss");
        edit["EndDateTime"] = past.AddHours(2).ToString("yyyy-MM-ddTHH:mm:ss");
        edit["Title"] = "Coordinated Edit";
        var token = await FormTokenAsync(participant, "/Registrations/Mine");
        var registrationFields = new Dictionary<string, string> { ["__RequestVerificationToken"] = token };
        var commandFields = new Dictionary<string, string>
        { ["__RequestVerificationToken"] = await FormTokenAsync(secondOrganizer, "/Events/Create") };
        var commandPath = pair switch
        {
            "publish" => $"/Events/Publish/{id}",
            "organizer-cancel" => $"/Events/Cancel/{id}",
            "admin-cancel" => $"/Admin/CancelEvent/{id}?page=2&pageSize=25",
            "registration-cancel" => $"/Registrations/Cancel/{registrationId}",
            _ => $"/Admin/CancelEvent/{id}?page=2&pageSize=25"
        };
        Task<HttpResponseMessage> A() => pair == "register-cancel"
            ? SendFormAsync(participant, $"/Registrations/Register/{id}", registrationFields)
            : SendFormAsync(organizer, $"/Events/Edit/{id}", edit);
        Task<HttpResponseMessage> B() => pair == "registration-cancel"
            ? SendFormAsync(participant, commandPath, registrationFields)
            : SendFormAsync(secondOrganizer, commandPath, commandFields);
        Task<HttpResponseMessage>? first = null, second = null;
        try
        {
            first = editOrRegisterFirst ? A() : B();
            await gate.Held.Task.WaitAsync(TimeSpan.FromSeconds(15));
            second = editOrRegisterFirst ? B() : A();
            await gate.Attempted.Task.WaitAsync(TimeSpan.FromSeconds(15));
            await ObserveSqlWaitAsync(database, gate.HolderSession);
            Assert.False(second.IsCompleted);
        }
        finally
        {
            gate.Release.TrySetResult();
            if (first is not null) await first.WaitAsync(TimeSpan.FromSeconds(20));
            if (second is not null) await second.WaitAsync(TimeSpan.FromSeconds(20));
        }
        Assert.NotNull(first);
        Assert.NotNull(second);
        var a = await (editOrRegisterFirst ? first : second);
        var b = await (editOrRegisterFirst ? second : first);
        Assert.Equal(HttpStatusCode.Redirect, a.StatusCode);
        Assert.Equal(HttpStatusCode.Redirect, b.StatusCode);
        if (pair.Contains("admin") || pair == "register-cancel")
        {
            Assert.Contains("page=2", b.Headers.Location!.ToString());
            Assert.Contains("pageSize=25", b.Headers.Location.ToString());
        }
        await using var verify = database.CreateContext();
        var saved = await verify.Events.AsNoTracking().SingleAsync(e => e.Id == id);
        var count = await verify.Registrations.CountAsync(r => r.EventId == id);
        Assert.Equal(ownerId, saved.OrganizerId);
        Assert.True(count <= saved.Capacity);
        if (pair == "register-cancel")
        {
            Assert.Equal(EventStatus.Cancelled, saved.Status);
            Assert.Equal(editOrRegisterFirst ? 1 : 0, count);
            Assert.Equal(editOrRegisterFirst ? $"/Events/Details/{id}" : "/Events", Location(a).AbsolutePath);
        }
        else if (pair == "registration-cancel")
        {
            Assert.Equal(past, saved.StartDateTime);
            Assert.Equal(editOrRegisterFirst ? 1 : 0, count);
        }
        else
        {
            Assert.Equal(pair == "publish" ? (editOrRegisterFirst ? EventStatus.Draft : EventStatus.Published)
                : (editOrRegisterFirst ? EventStatus.Published : EventStatus.Cancelled), saved.Status);
            Assert.Equal(editOrRegisterFirst || pair == "publish" ? past : new DateTime(2026, 5, 1, 10, 0, 0), saved.StartDateTime);
        }
    }
}
