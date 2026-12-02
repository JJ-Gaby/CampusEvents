# Campus Events Management System (CEMS)

## Current acceptance status — 2026-12-02

CEMS is deployed at https://cems-leyra.azurewebsites.net/Events.
Main deployment commit: 6e95c4dbec985daf87984cf2e66465d30e53618e.
The gated CI/CD run completed successfully:
https://github.com/JJ-Gaby/CampusEvents/actions/runs/46933952033.
Its 144 SQL/HTTP tests passed (0 failures/skips, 9m58s); OIDC deployment and
HTTPS smoke passed. Release ZIP SHA-256:
B72FDB7DE4344485437019A152616151C432FDBCC424D0C458184290287D51AB.

Initial Administrator provisioning, SQL schema, limited runtime, protected
connection, narrow firewall and Puerto Rico time are verified. The user approved
App Service's default persistent key repository for this classroom deployment,
with its lack of additional Data Protection encryption at rest recorded as a
limitation. Hosted public HTTP/error/authorization-challenge/static checks passed.
The separate deliberate CI failure and successful recovery were observed; the
exercise PR was closed without merging.

Hosted role/workflow writes were exercised using the user-selected verification
accounts: Identity, Organizer grants, Category rules, ownership, publish, roster
permissions, registration/duplicate/capacity guards, cancellation and antiforgery.
The Draft was deleted; a verifier assertion incorrectly matched its success
notice and was corrected. SQL independently confirmed the deletion and cleanup
of the Administrator's temporary Organizer membership. Two Events and one
Registration remained identical after restart. A separate private check confirmed
that the same Secure/HttpOnly Administrator cookie survived another restart
without login. No password or cookie value is included in public evidence.

Acceptance remains PARTIAL for full per-role browser/keyboard/viewport coverage
and remaining manual delivery observations. The authorized hosted performance
check passed with 500 Events and 2,000 Registrations; see Project1-Traceability. Two browsers were observed locally; that is not full hosted role
coverage. Monthly cost alerts for the cemsproj resource group are configured
and verified at USD 5 and USD 10, using the user-approved recipient. These
notifications are not a spending cap; email delivery has not been tested.
The final capstone instructions were reviewed; delivery videos are excluded from the current work and have not been supplied.
Earlier dated checkpoints below are historical, including statements that SQL,
Administrator provisioning, Azure deployment or CI recovery were still pending.

Course Project #1 — server-rendered ASP.NET Core MVC application.

## Prerequisites

- .NET SDK 10.0.402 (`net10.0`); ASP.NET Core/EF Core 10.0.13.
- SQL Server Express LocalDB on Windows (`(localdb)\MSSQLLocalDB`), or an explicitly approved SQL Server endpoint.

## Run from the solution folder

Clone the public repository and enter its root first:

```cmd
git clone https://github.com/JJ-Gaby/CampusEvents.git
cd CampusEvents
```

```cmd
dotnet tool restore
dotnet restore
dotnet build
dotnet test
dotnet run --project src/CampusEvents
```

Before running for the first time, configure the Development connection outside
tracked files and apply the existing migration:

```cmd
dotnet user-secrets init --project src/CampusEvents
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\MSSQLLocalDB;Database=CampusEventsDb;Trusted_Connection=True" --project src/CampusEvents
dotnet ef database update --project src/CampusEvents --startup-project src/CampusEvents -- --environment Development
```

`dotnet-ef` and EF Core use version 10.0.13. Never reset an existing database as
part of normal setup. The Development initializer adds missing sample rows;
it preserves existing sample IDs, dates and values. It is not run in Production.

Lesson 4 adds the `AddIdentityAuthentication` migration. Apply pending migrations
with the same database-update command before starting the upgraded application.
Development startup also requires these four keys in the existing User Secrets
store: `SeedAccounts:Administrator:Email`, `SeedAccounts:Administrator:Password`,
`SeedAccounts:Organizer:Email` and `SeedAccounts:Organizer:Password`. Configure
different emails and strong unique passwords outside tracked files. Passwords
must satisfy the configured minimum of eight characters, uppercase/lowercase
letters and a digit. Do not copy classroom credentials into source control.

The application uses the user-specified Puerto Rico campus time zone. The Windows identifier is
`SA Western Standard Time` (UTC-04, without seasonal daylight-saving changes).
Stored `DateTime` values represent local wall-clock times. Tests use an explicit
fixed UTC-04 clock, independently of the machine clock.

Tests create separate `CemsL02Test_<GUID>` databases from the real migration and
delete only their own databases. The default test endpoint is LocalDB/master;
an authorized alternate test server can be configured with `CEMS_TEST_SQLSERVER`
targeting `master`. Tests never use the application's `DefaultConnection`.

If you want to use HTTPS run:

```cmd
dotnet dev-certs https --trust
```

once, from then on only this:

```cmd
dotnet run --project src/CampusEvents --launch-profile https
```

If dependency restore reports a vulnerability, inspect the package advisory. Update the affected direct dependency to a compatible patched version, then rebuild and retest.

```cmd
dotnet package update --vulnerable --project src/CampusEvents
```

Open the URL printed by the application and select Events.

## Current scope

The application serves Home, Privacy, a persisted public Events catalog and
Published and Cancelled Event Details through MVC, with shared navigation and project-owned
CSS. The catalog selects only Published future Events, ordered by start time
and ID. It supports title/location search, Category filtering and bounded
10/25/50 pagination. First/Previous/Next/Last links preserve criteria; the GET
form restarts at page 1, and Clear preserves page size. Invalid explicit page
sizes return an explanatory HTML 400. Draft and missing Details requests return
HTML 404. Cancelled Details displays a cancellation notice through its known URL.

Register and Login are available to anonymous visitors. Registration returns
to Events with confirmation and does not sign in automatically. `/Participant`
requires authentication and displays the signed-in account name. Logout is an
antiforgery-protected POST. Organizer and Administrator memberships are seeded
only in Development; every authenticated account has Participant access without
a separate Participant role. The Organizer-only probe exists in the test
assembly, not as a production application feature.

Development seeds three Categories, one organizer and the five lesson sample
Events. The seed exercise adds a sixth row, Study Skills Workshop, so a fresh
dataset has three public upcoming Events. Details displays configured capacity,
current Registrations and remaining availability. Lesson 3 does not change the models,
schema, migrations or permanent Development seed definitions. Its 52 pagination
practice Events were inserted and removed only in a separate private database;
they are not part of normal startup.

Verification evidence is recorded in [docs/requisitos-leccion-02.md](docs/requisitos-leccion-02.md).
The required exercise diagram and explanations are in
[docs/ejercicios-leccion-02.md](docs/ejercicios-leccion-02.md).

Lesson 3 results, dataset boundaries and the commit reference are recorded in
[docs/requisitos-leccion-03.md](docs/requisitos-leccion-03.md). Its exercise
deliverables are in [docs/ejercicios-leccion-03.md](docs/ejercicios-leccion-03.md).

Lesson 4 evidence and exercise deliverables are in
[docs/requisitos-leccion-04.md](docs/requisitos-leccion-04.md) and
[docs/ejercicios-leccion-04.md](docs/ejercicios-leccion-04.md).

Lesson 5 adds Organizer-only Manage, Create and owned-Draft Edit forms with
server-side validation, ownership checks and protected server-assigned fields.
Its required evidence and exercises are in
[docs/requisitos-leccion-05.md](docs/requisitos-leccion-05.md) and
[docs/ejercicios-leccion-05.md](docs/ejercicios-leccion-05.md).

Lesson 6 adds guarded Publish/Cancel, Draft deletion confirmation, Published
Edit and direct Cancelled Details. Evidence and required exercises are in
[docs/requisitos-leccion-06.md](docs/requisitos-leccion-06.md) and
[docs/ejercicios-leccion-06.md](docs/ejercicios-leccion-06.md).

Lesson 7 adds current Participant Registrations, live availability, My
Registrations and protected cancellation. Apply the new
`AddParticipantRegistrations` migration with the database-update command above.
Registration and Published Capacity Edit coordinate through SQL Server Event-row
locks; Draft deletion checks current Registrations. Evidence and required
exercises are in [docs/requisitos-leccion-07.md](docs/requisitos-leccion-07.md) and
[docs/ejercicios-leccion-07.md](docs/ejercicios-leccion-07.md).

Lesson 8 adds owned-Event participant oversight, the Organizer+Administrator
read exception, paginated Administrator Event oversight/cancellation, Organizer
membership management and Category administration. Apply
`EnforceCategoryNameUniqueness` with the database-update command above after
checking existing Category names for conflicts and the 100-character limit.
Evidence and required exercises are in
[docs/requisitos-leccion-08.md](docs/requisitos-leccion-08.md) and
[docs/ejercicios-leccion-08.md](docs/ejercicios-leccion-08.md).

## Final local checkpoint and handoff

Lesson 9 retains the MVC/Razor application and SQL Server fixture. It adds
generic uncached HTTP 500 responses, a five-POST/minute/IP/route lab limit for
Login and account creation, metadata-only HTTP diagnostics and bounded security
events. It coordinates Publish, Organizer/Admin Cancel and Participant Cancel
with Edit/Register through the same Event-row lock. Identity lockout behavior
remains unchanged. No new schema migration is required by Lesson 9.

Repository layout: application in `src/CampusEvents`, relational/HTTP tests in
`tests/CampusEvents.Tests`, supplied lesson references in `Lessons`, and required
evidence/operational handoff in `docs`. Configure the four Development seed keys
listed above with your own protected values before running. They are never
seeded in Production. To run without `--project`, first change directory to
`src/CampusEvents`, then use `dotnet run`.

Before applying a migration, confirm database identity, current migration
history, expected pending changes and recovery plan. Never reset an existing
database to make startup succeed. Runtime SQL permissions and deployment/schema
permissions must be reviewed separately for the selected host.

Two distinct final-seat evidence procedures are documented: the automated
isolated competing-request test checks outcomes/final rows; a deliberately held
SQL Event lock and separate pending request demonstrate actual blocking. See
[Lesson 7 evidence](docs/requisitos-leccion-07.md). Lesson 9 adds controlled
cross-workflow lock orders with bounded waits and SQL observation. Run all tests
using the solution commands above; the fixture requires authorized SQL Server
and does not substitute InMemory or SQLite.

For a local Release candidate:

```cmd
dotnet publish src/CampusEvents/CampusEvents.csproj -c Release -o artifacts/CampusEvents-Release
tar -cf artifacts/CampusEvents-Release.tar -C artifacts/CampusEvents-Release .
certutil -hashfile artifacts/CampusEvents-Release.tar SHA256
```

Generated artifacts are ignored. Deployment uses a host-approved protected
`ConnectionStrings__DefaultConnection`, Production environment, separate
migration authority, appropriate runtime, persistent protected Data Protection
keys, HTTPS/trusted-proxy configuration and an approved time-zone/DST policy.
Lesson 9 v2.6 specifies Windows Azure App Service (.NET 10, Free F1) and Azure
SQL Database when the subscription is eligible for the free offer. The approved
Basic credit-backed fallback and current deployment progress are recorded below.
Local timings and browser samples do not certify the Azure host.
Browser evidence distinguishes Edge
from the integrated Chromium client; a second major desktop brand remains to
be tested before claiming full compatibility.

## Reproduce the Azure deployment

The selected path is Lesson 10's hybrid deployment, using the existing Windows
App Service and Azure SQL resources. Live catalog:
[CEMS on Azure](https://cems-leyra.azurewebsites.net/Events).

1. Build and test using the commands above. Provision compatible Azure SQL and
   Windows App Service resources only after confirming region, subscription and
   pricing. The current deployment uses Free F1 and the approved SQL Basic fallback.
2. Apply the committed migrations with separate migration authority. Give the
   application a limited SQL runtime identity; never place migration credentials
   in the application's connection setting or run Development seeding there.
3. In App Service's protected environment settings configure
   `ASPNETCORE_ENVIRONMENT=Production`,
   `CampusTimeZoneId=SA Western Standard Time`, and
   `ConnectionStrings__DefaultConnection` with the runtime credential, encrypted
   SQL transport and certificate validation. Require HTTPS and TLS 1.2 or later;
   authorize only the necessary SQL firewall sources. Keep durable Data Protection
   keys under the approved operator custody.
4. Configure GitHub-to-Azure OIDC for the actual repository and `main` branch,
   scoped to the target Web App. Set GitHub secrets `AZURE_CLIENT_ID`,
   `AZURE_TENANT_ID`, `AZURE_SUBSCRIPTION_ID`, and Actions variable
   `AZURE_WEBAPP_NAME`. These identifiers/settings do not contain the SQL password.
5. Merge a reviewed change into `main`, or select **Actions → CEMS Azure Deploy →
   Run workflow → main**. The workflow restores, builds and tests against isolated
   SQL LocalDB, publishes a Release ZIP, records its SHA-256 and deploys exactly
   that same run's artifact only after CI succeeds. It does not apply migrations.
6. Verify HTTPS `/Events`, authentication and role workflows, generic error
   handling, logs and persistence after restart. Use the separate initial
   Administrator utility only for a newly provisioned empty Identity database,
   following its approved procedure below. Never rerun it to reset existing users.

See the [deployment SOP](docs/Operations-SOP.md) for evidence, rollback boundaries
and operator checks. Keep credentials, log archives and generated artifacts out
of Git. Cost alerts warn; they do not stop Azure charges.

Required handoff and verification records:

- [Capstone requirements traceability matrix](RTM.MD)
- [Project traceability and acceptance](docs/Project1-Traceability.md)
- [Production readiness and pending owners](docs/Production-Readiness.md)
- [Deployment SOP and Release digest](docs/Operations-SOP.md)
- [Recovery runbook and incident playbook](docs/Recovery-and-Incident-Response.md)
- [Lesson 9 exercises](docs/ejercicios-leccion-09.md)
- [Lesson 10 exercises](docs/ejercicios-leccion-10.md)

HTTP diagnostics log method/path/status/duration only; path identifiers and
security-event IDs still need restricted access. Never publish logs containing
credentials or participant rosters. Audit both projects with `dotnet package
list --include-transitive --vulnerable` using the appropriate `--project`,
review compatible fixes, and rebuild/retest before another Release.

## Historical deployment preparation checkpoint — 2026-12-02

This checkpoint predates the successful deployment recorded at the top of this
README. Its pending statements describe that earlier stage.

The user selected Azure App Service to follow Lesson 09. Azure SQL `cemsdb`
on `cemsproje.database.windows.net` is Online in Spain Central: Basic, 5 DTU,
2 GB, with a portal estimate of USD 4.90/month. This credit-backed fallback
follows the instructor guidance relayed by the user after the free offer failed.
The Windows Free F1 Web App is `cems-leyra`:
https://cems-leyra.azurewebsites.net. CEMS has not yet been deployed there.

The lesson's `.github/workflows/cems-deploy-azure.yml` has been restored locally.
It calls real-SQL CI, downloads that run's commit-specific Release ZIP, uses
OIDC scoped to main, deploys the ZIP, and checks HTTPS `/Events`. It does not
apply migrations. It has not yet been committed, pushed or executed.
Vercel is no longer the selected application host; its repository deployment
files have been removed. Its external GitHub integration remains connected.

The user specified Puerto Rico time. `CampusTimeZoneId` is explicitly
`SA Western Standard Time` (UTC-04, no seasonal daylight-saving changes for
current campus dates), validated at startup. Application eligibility uses the
injected UTC clock converted to this configured zone, independently of the host
zone. Stored wall-clock values are not reinterpreted as UTC or migrated.

On 2026-12-02 the operator verified cemsdb had zero user tables and no migration
history, then applied all four reviewed migrations with separate administrator
authority. Latest: 20261116173323_EnforceCategoryNameUniqueness. No sample rows
or Development accounts were seeded. The separate cems_runtime user is created
and verified with reader/writer roles, without db_owner, CREATE TABLE or ALTER
on Events. Next: configure the protected App Service connection and agree
the initial Production Administrator procedure. Then publish and verify actual
role workflows, permissions, HTTPS, durable keys and persistence after restart.
Remote acceptance remains incomplete; no functional deployment is claimed.

Historical dated checkpoints below retain their original execution context.
This checkpoint supersedes statements that the application database is absent,
that Vercel is the selected target, or that the time zone is undecided.

Local verification on 2026-12-02: Release build/publish succeeded; 144/144 tests
passed with 0 failures/skips (9m22s). A local Production process using the limited
Azure SQL runtime user returned /Events 200 and /Account/Login 200; the generic
error route returned 500. App Service deployment and remote acceptance remain pending.

## Current lesson references and initial Administrator

The supplied Lesson 09 v4.0.0 covers hardening, CI and Release engineering;
Lesson 10 v2.0.0 covers cloud deployment and acceptance. Their example paths
and net11.0 commands are adapted to this repository's actual net10.0 target.
The selected deployment path is hybrid and reuses the existing Azure resources.

`tools/CampusEvents.AdminBootstrap` is an operator-only initial provisioning
command, separate from the hosted web application. Its procedure was approved
by the user on 2026-12-02 and executed successfully; count-only SQL verification
confirmed one Administrator and no Organizer membership. It requires an empty user table,
the expected cemsproje/cemsdb schema and verified TLS. It uses Identity to hash
a newly entered Production password, creates the two application roles and
assigns only Administrator to the new account in one transaction. It adds no
sample data, HTTP endpoint, migration or startup seeding.

Build it with `dotnet build tools/CampusEvents.AdminBootstrap -c Release`.
On Windows, the authorized operator may pass `--credential-file` followed by
the path to a PSCredential CLIXML encrypted by Windows for that same user and
computer. Only the local path appears in arguments; the tool decrypts it in
memory. Alternatively supply `CEMS_BOOTSTRAP_CONNECTION` privately in the
process environment using migration authority. Run the built console program
interactively. Do not put the connection value in command arguments,
tracked files, GitHub Actions or the Web App. The console asks for a new email,
hidden password, repeated password and explicit confirmation. Existing users
or an unexpected schema stop the initial-only procedure. Never reuse the
Development credentials. Record success without copying passwords or email
addresses into public evidence.

Local static-asset verification after removing unnecessary UseStaticFiles:
CSS is served by MapStaticAssets, with query fingerprinting from
asp-append-version, gzip (1919 bytes), Cache-Control no-cache and ETag-based
304 revalidation. Browser Network/cache and deployed observations remain
separate checks; no public immutable policy is applied to personalized HTML.
