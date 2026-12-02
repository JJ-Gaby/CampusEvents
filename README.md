# Campus Events Management System (CEMS)

Course Project #1 — server-rendered ASP.NET Core MVC application.

## Prerequisites

- .NET SDK 10.0.402 (`net10.0`); ASP.NET Core/EF Core 10.0.13.
- SQL Server Express LocalDB on Windows (`(localdb)\MSSQLLocalDB`), or an explicitly approved SQL Server endpoint.

## Run from the solution folder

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

The host must use the institution-approved campus time zone. This local run used
`SA Western Standard Time` (UTC-04); no institution-wide policy is assumed.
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
SQL Database when the subscription is eligible for the free offer. Azure
provisioning and GitHub execution are deferred at the user's request while
the local work is completed. No live deployment URL, subscription, approved
time policy or production credentials have been supplied. Local timings and browser
samples do not certify an unknown host. Browser evidence distinguishes Edge
from the integrated Chromium client; a second major desktop brand remains to
be tested before claiming full compatibility.

Required handoff and verification records:

- [Capstone requirements traceability matrix](RTM.MD)
- [Project traceability and acceptance](docs/Project1-Traceability.md)
- [Production readiness and pending owners](docs/Production-Readiness.md)
- [Deployment SOP and Release digest](docs/Operations-SOP.md)
- [Recovery runbook and incident playbook](docs/Recovery-and-Incident-Response.md)
- [Lesson 9 exercises](docs/ejercicios-leccion-09.md)

HTTP diagnostics log method/path/status/duration only; path identifiers and
security-event IDs still need restricted access. Never publish logs containing
credentials or participant rosters. Audit both projects with `dotnet package
list --include-transitive --vulnerable` using the appropriate `--project`,
review compatible fixes, and rebuild/retest before another Release.

## GitHub Actions and Vercel deployment

The CI quality gate is retained from Lesson 9. At the user's request, CD now
targets Vercel instead of the lesson's Azure hosting target.

- [.github/workflows/cems-ci.yml](.github/workflows/cems-ci.yml): pull requests
  to `main`, manual runs and reusable calls restore/build/test on Windows with
  real SQL Server LocalDB, then publish a Release ZIP and SHA-256. TRX evidence
  is retained even if a test fails.
- CD uses Vercel's direct GitHub integration. The `campus-events` project in
  team CEMS is connected to `JJ-Gaby/CampusEvents`, with access limited to that
  repository. Vercel builds the source revision using `Dockerfile.vercel` and
  the Container preset; it does not consume CI's ZIP or apply SQL migrations.
  CI also runs on pushes to `main`, with the check name `CEMS CI`.

Project: https://vercel.com/cems6/campus-events. Root Directory is the repository
root and Framework Preset is Container. This direct integration does not require
a `VERCEL_TOKEN` GitHub secret; no deployment token was created. The earlier
VERCEL_ORG_ID and VERCEL_PROJECT_ID secrets are unused by this path.
Vercel's Container Runtime is currently beta. `vercel.json` enables Git deployments.
After the updated CI workflow has run on GitHub, import its `CEMS CI` check in
Vercel's Deployment Checks and require it before Production promotion. This gate
is **not configured yet**: Vercel currently finds no checks on remote `main`.
The deployment configuration must be present on GitHub before Vercel can build it.
Configure `ASPNETCORE_ENVIRONMENT=Production` and the private runtime-only
`ConnectionStrings__DefaultConnection` in Vercel's Production environment.
Use `PORT=8080` if overriding the container's default environment. Verify the
deployed `/Events` URL after configuration and deployment; preserve deployment
protection when testing preview URLs.
Keep SQL migration
credentials separate from runtime and GitHub Actions.

Generate the reviewable schema script locally:

```cmd
dotnet ef migrations script --idempotent --project .\src\CampusEvents\CampusEvents.csproj --startup-project .\src\CampusEvents\CampusEvents.csproj -o .\artifacts\cems-idempotent.sql
```

The script is an ignored local artifact; generation does not apply migrations.
Before remote execution, review the schema and target, establish the limited
SQL runtime user, restrictive firewall rules, persistent session keys and a
course-approved Production Administrator bootstrap. Development seeds stay
disabled in Production. SQL Server must be externally hosted and reachable from
Vercel; SQL LocalDB is only for local development/CI. Configure a durable shared
Data Protection key store before relying on login across container replacements.
Follow the database steps in the supplied Lesson 9 and
[Operations SOP](docs/Operations-SOP.md).

GitHub CI success/failure gates, Vercel deployment, the live URL and authenticated
remote persistence checks remain **NOT EXECUTED** until the remote work begins.
Local test results do not establish that the GitHub runner or Vercel target works.

## Current Azure status — December 1, 2026

Azure for Students has been activated. Logical servers were created in Chile
Central, Belgium Central and Spain Central, but their free `cemsdb` creation
attempts failed with `ProvisioningDisabled`. No successful remote database or
application deployment has been verified. The earlier statement that no
subscription was supplied is historical and is superseded by this record.
Azure remains the original Lesson 9 target; CD has since
been changed to Vercel's direct Git integration at the user's request. The following records the earlier
Azure setup, whose resources and GitHub secrets have not been deleted.

Azure CLI subsequently created `cems-leyra` on the Windows Free F1 plan
`cems-leyra-f1` in Spain Central, with HTTPS Only enabled. Its hosting endpoint
is https://cems-leyra.azurewebsites.net; CEMS has not been deployed there yet.
The `cems-github-deploy` identity trusts this repository's immutable OIDC subject
for `main` and has Website Contributor scoped only to this Web App. All three
required GitHub Actions secrets and `AZURE_WEBAPP_NAME` are configured.
GitHub CI/CD execution, the application SQL database and production acceptance
remain pending; the Spain SQL server currently contains only `master`.
The CLI retry using General Purpose serverless Gen5 (2 vCores, 0.5 minimum),
32 GB, `useFreeLimit=true` and `AutoPause` also failed with
`ProvisioningDisabled`; no application database was created. App Service now
has `ASPNETCORE_ENVIRONMENT=Production`, minimum TLS 1.2 and FTPS disabled.
Deployment remains blocked by Lesson 9 Step 3's required free SQL offer and
Step 5's requirement to apply the schema before the first application deployment.
