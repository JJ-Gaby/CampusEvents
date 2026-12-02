using System.Data;
using System.Text;
using System.Security.Cryptography;
using System.Xml.Linq;
using CampusEvents.Data;
using CampusEvents.Models;
using CampusEvents.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

int exitCode;
try { exitCode = await BootstrapAsync(args); }
catch (Exception exception)
{
    Console.Error.WriteLine(exception is SqlException sql
        ? $"Database operation refused (SQL error {sql.Number}). No success is claimed."
        : "Provisioning did not complete. Review the operator log; no success is claimed.");
    exitCode = 2;
}
if (!Console.IsInputRedirected)
{
    Console.WriteLine("Press any key to close this window.");
    Console.ReadKey(intercept: true);
}
return exitCode;

static async Task<int> BootstrapAsync(string[] args)
{
// Operator-only initial provisioning; this program exposes no HTTP endpoint.
var rawConnection = Environment.GetEnvironmentVariable("CEMS_BOOTSTRAP_CONNECTION");
if (string.IsNullOrWhiteSpace(rawConnection) && args.Length == 2 && args[0] == "--credential-file")
{
    if (!OperatingSystem.IsWindows())
    {
        Console.Error.WriteLine("The credential file requires its original Windows user and computer.");
        return 2;
    }
    var document = XDocument.Load(args[1]);
    var encryptedPassword = document.Descendants().Single(e => e.Name.LocalName == "SS"
        && (string?)e.Attribute("N") == "Password").Value;
    var userName = document.Descendants().Single(e => e.Name.LocalName == "S"
        && (string?)e.Attribute("N") == "UserName").Value;
    var clearBytes = ProtectedData.Unprotect(Convert.FromHexString(encryptedPassword), null,
        DataProtectionScope.CurrentUser);
    try
    {
        rawConnection = new SqlConnectionStringBuilder
        {
            DataSource = "tcp:cemsproje.database.windows.net,1433",
            InitialCatalog = "cemsdb",
            UserID = userName,
            Password = Encoding.Unicode.GetString(clearBytes),
            Encrypt = SqlConnectionEncryptOption.Mandatory,
            TrustServerCertificate = false,
            ConnectTimeout = 30
        }.ConnectionString;
    }
    finally { CryptographicOperations.ZeroMemory(clearBytes); }
}
if (string.IsNullOrWhiteSpace(rawConnection))
{
    Console.Error.WriteLine("Supply CEMS_BOOTSTRAP_CONNECTION privately with migration authority.");
    return 2;
}

var target = new SqlConnectionStringBuilder(rawConnection);
if (target.DataSource != "tcp:cemsproje.database.windows.net,1433" || target.InitialCatalog != "cemsdb"
    || target.TrustServerCertificate || !target.Encrypt.Equals(SqlConnectionEncryptOption.Mandatory))
{
    Console.Error.WriteLine("Expected cemsproje/cemsdb with verified TLS. No changes made.");
    return 2;
}
Environment.SetEnvironmentVariable("CEMS_BOOTSTRAP_CONNECTION", null);

Console.WriteLine("Target: cemsproje.database.windows.net / cemsdb");
Console.WriteLine("Use a new Production identity and password, separate from Development accounts.");
Console.Write("New Administrator email: ");
var email = Console.ReadLine()?.Trim();
if (string.IsNullOrWhiteSpace(email) || !System.Net.Mail.MailAddress.TryCreate(email, out var address)
    || address.Address != email)
{
    Console.Error.WriteLine("A valid email is required. No changes made.");
    return 2;
}
Console.Write("New password (hidden): ");
var password = ReadPassword();
Console.Write("Repeat password (hidden): ");
var confirmation = ReadPassword();
if (password != confirmation)
{
    Console.Error.WriteLine("Passwords differ. No changes made.");
    return 2;
}
if (password.Length < 8 || !password.Any(c => c is >= 'a' and <= 'z')
    || !password.Any(c => c is >= 'A' and <= 'Z') || !password.Any(c => c is >= '0' and <= '9'))
{
    Console.Error.WriteLine("Password requires at least 8 characters, an uppercase letter, a lowercase letter and a digit. No changes made.");
    return 2;
}
Console.Write("Type CREATE INITIAL ADMINISTRATOR to authorize this account: ");
if (Console.ReadLine() != "CREATE INITIAL ADMINISTRATOR")
{
    Console.Error.WriteLine("Cancelled. No changes made.");
    return 2;
}

var services = new ServiceCollection();
services.AddLogging();
services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(rawConnection));
services.AddIdentityCore<ApplicationUser>(options =>
{
    options.User.RequireUniqueEmail = true;
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = false;
}).AddRoles<IdentityRole>().AddEntityFrameworkStores<ApplicationDbContext>();
await using var provider = services.BuildServiceProvider();
await using var scope = provider.CreateAsyncScope();
var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
if (await db.Users.AnyAsync())
{
    Console.Error.WriteLine("Initial bootstrap requires an empty user table. No changes made.");
    return 2;
}
if ((await db.Database.GetAppliedMigrationsAsync()).LastOrDefault()
    != "20261116173323_EnforceCategoryNameUniqueness")
{
    Console.Error.WriteLine("Unexpected schema checkpoint. No changes made.");
    return 2;
}

var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
foreach (var roleName in new[] { RoleNames.Administrator, RoleNames.Organizer })
{
    if (!await roles.RoleExistsAsync(roleName)) Ensure(await roles.CreateAsync(new IdentityRole(roleName)));
}
var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
var user = new ApplicationUser { UserName = email, Email = email, DisplayName = "CEMS Administrator" };
Ensure(await users.CreateAsync(user, password));
Ensure(await users.AddToRoleAsync(user, RoleNames.Administrator));
await transaction.CommitAsync();
Console.WriteLine("Initial Production Administrator created. No sample data or Organizer membership added.");
return 0;

static void Ensure(IdentityResult result)
{
    if (!result.Succeeded)
        throw new InvalidOperationException("Identity operation refused: " + string.Join(", ", result.Errors.Select(e => e.Code)));
}

static string ReadPassword()
{
    var value = new StringBuilder();
    while (true)
    {
        var key = Console.ReadKey(intercept: true);
        if (key.Key == ConsoleKey.Enter) { Console.WriteLine(); return value.ToString(); }
        if (key.Key == ConsoleKey.Backspace) { if (value.Length > 0) value.Length--; }
        else if (!char.IsControl(key.KeyChar)) value.Append(key.KeyChar);
    }
}
}
