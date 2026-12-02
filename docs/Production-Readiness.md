# Production readiness — Lesson 09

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

## Historical release preparation — 2026-12-02

Baseline: Lesson 09 v4.0.0 and Lesson 10 v2.0.0. The supplied examples are
adapted to the actual net10.0 application, existing paths and EF Core 10.0.13;
no framework upgrade or replacement application is required. The selected path
is hybrid: existing Azure resources and separately reviewed schema preparation,
then GitHub Actions CI and OIDC application deployment.

- Azure SQL cemsdb is Online on cemsproje in Spain Central: Basic, 5 DTU, 2 GB.
  The user approved the credit-backed fallback after free provisioning failed;
  the portal estimate is USD 4.90/month, not a hard USD 5 lifetime limit.
- Four reviewed migrations are applied; latest is
  20261116173323_EnforceCategoryNameUniqueness. No Development seeds ran remotely.
- cems_runtime has reader/writer roles and verified absence of db_owner,
  CREATE TABLE and ALTER on Events. Its connection is stored only in protected
  App Service settings. Migration authority is separate.
- cems-leyra uses Windows Free F1, .NET 10, Production, HTTPS Only, TLS 1.2
  minimum and disabled FTPS. Its current outbound IPs have single-address SQL
  firewall rules; broad Allow Azure services is not enabled.
- Puerto Rico campus time uses validated SA Western Standard Time, independently
  of the host zone. Three fixed-clock tests cover seasonal offset and exact start.
- Final local regression passed 144/144 (8m38s), with zero failures/skips,
  after removing unnecessary static middleware. Release build/publish succeeded.
- Local Production against the real Azure SQL runtime user: Events/Login 200,
  generic Error 500; CSS gzip 200 (1919 bytes), ETag revalidation 304. Rendered
  CSS uses asp-append-version query fingerprinting and observed Cache-Control
  no-cache. These are HTTP-client observations, not a deployed browser cache test.
- The operator-only initial Administrator tool is prepared and its procedure is
  explicitly approved by the user. It is pending private interactive execution;
  compilation and missing-credential refusal are verified. No public endpoint,
  startup seeding or automatic privilege grant is added to the web application.
- Azure CD is prepared locally. No successful CEMS Azure deployment or hosted
  acceptance is claimed. The existing open PR and remote CI precede these edits.
- Vercel repository deployment files are removed. Its external GitHub integration
  remains connected; it is no longer the selected hosting path.

Remaining release evidence: deliberate remote CI failure and repair, final CI
artifact and checksum, actual Azure CD, all hosted role workflows, runtime writes,
refresh/restart persistence, cookies/key custody and host diagnostics, two major
browsers/keyboard/viewports, deployed static-asset and performance observations.
Institutional retention, recovery objectives and identity governance are recorded
as unresolved policies, not invented approvals. No videos have been supplied.

The dated material below is historical evidence. Statements about missing SQL,
Vercel as the current target, old test counts or an undecided time zone describe
their original checkpoint and do not override this current status.

## Historical evidence and original procedures

## Historical deployment preparation — 2026-12-02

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
Previous Vercel records below are historical; Vercel is no longer the selected
application host. Its existing external integration has not been disconnected.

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


## Estado actual — 2026-12-01

Evidencia remota posterior: commit 019c31a publicado en lesson-09, PR #1 abierta sin fusionar. CEMS CI run 46790534778 terminó correctamente: 141 aprobadas, 0 fallidas/omitidas; Release y TRX subidos. Check CEMS CI agregado en Vercel para Production; rama main y asignación automática de dominios desactivada mientras falta SQL. Primer build del contenedor correcto, pero /Events devuelve 500 y los logs indican DefaultConnection ausente. No se declara despliegue funcional. Las otras regiones permitidas, Canada Central y North Central US, devolvieron por CLI que SQL provisioning está restringido. El usuario aplazó la decisión sobre PostgreSQL/Neon; SQL Server permanece sin cambios. Esta evidencia sustituye las afirmaciones anteriores de CI no ejecutado o check no configurado.

Destino actual solicitado: Vercel, proyecto campus-events del equipo CEMS, conectado directamente a JJ-Gaby/CampusEvents con acceso limitado al repositorio y preset Container. El contenedor compila la revisión del repositorio; CI conserva las pruebas SQL LocalDB y el artefacto Release. El check CEMS CI debe importarse en Deployment Checks cuando exista su primera ejecución remota; la conexión por sí sola no impone ese bloqueo. No se creó token Vercel. Nuevo intento gratuito en los tres servidores existentes: ProvisioningDisabled en España, Bélgica y Chile. Base SQL, migraciones, conexión runtime y aceptación remota siguen pendientes. Lo siguiente conserva el historial Azure y local.

Reintento SQL por CLI: GP Serverless Gen5, 2 vCores/mínimo 0.5, 32 GB, useFreeLimit=true y AutoPause rechazado con ProvisioningDisabled en España. Verificación posterior: solo master; no se creó base de aplicación ni se habilitaron sobrecargos. App Service quedó en Production, TLS mínimo 1.2 y FTPS deshabilitado. Script idempotente existente revisado, sin aplicar a un destino remoto. No se desplegó CEMS: Steps 3 y 5 requieren oferta SQL gratuita operativa y esquema preparado antes de la primera publicación.

Actualización posterior por Azure CLI: creada `cems-leyra` en Spain Central, plan Windows Free F1 `cems-leyra-f1`, HTTPS Only habilitado. Endpoint de alojamiento: https://cems-leyra.azurewebsites.net (CEMS todavía no desplegado). Identidad `cems-github-deploy` con confianza OIDC limitada al repositorio y rama main, usando IDs inmutables, y Website Contributor solo sobre esta Web App. Configurados los tres secretos GitHub y la variable AZURE_WEBAPP_NAME. CI/CD aún no ejecutado; `cemsproje` contiene únicamente master, sin base de aplicación. El NO-GO de aceptación remota sigue vigente. Las referencias históricas a ausencia de alojamiento/OIDC quedan actualizadas por este registro.

La suscripción Azure for Students ya está activada. Hay servidores lógicos en Chile Central (`cemsproj`), Belgium Central (`cemsproject`) y Spain Central (`cemsproje`); los intentos de crear `cemsdb` gratuita fallaron con ProvisioningDisabled. Los tres firewalls quedaron limitados a la IPv4 cliente autorizada y con la excepción general de servicios Azure desactivada. No se comprobó una base remota creada ni una aplicación desplegada.

NO-GO remoto: faltan base SQL operativa, credencial runtime limitada, esquema migrado, bootstrap Administrator, key ring duradero/compartido, TLS/proxy/cookies y zona/DST verificados. CI/CD remoto y URL funcional siguen sin evidencia. Las menciones históricas de suscripción inexistente quedan actualizadas por este registro.

Fecha de evidencia original: 2026-11-17. Actualización v2.6: 2026-11-30. Alcance: revisión local; **NO-GO para despliegue**. El MD actualizado define Azure App Service Windows y Azure SQL con elegibilidad gratuita verificada. El usuario pidió completar primero el trabajo local; aún no se han configurado suscripción, recursos, zona institucional ni responsables nominales. Los cargos siguientes identifican al responsable que debe designarse; no representan aprobaciones recibidas. Las referencias anteriores a HOST NOT SPECIFIED describen la falta de un destino concreto configurado, no la ausencia de una plataforma en v2.6.

## Automatización y destino v2.6

Los workflows `cems-ci.yml` y `cems-deploy-azure.yml` están implementados según el MD. CI ejecuta pruebas relacionales reales, empaqueta el Release y registra SHA-256; CD depende de CI y consume el artefacto del mismo commit/run. La identidad OIDC solo se habilita en el job de despliegue desde main. No se ejecutan migraciones desde CD ni con la identidad web.

Estado remoto: **NOT EXECUTED / DEFERRED BY USER**. Pendientes: verificar oferta Azure for Students, SQL gratuito y cuota F1; recursos y firewall; principal runtime SQL limitado; autoridad de migración; bootstrap Administrator de Production aprobado; secretos/configuración del host; key ring y política horaria; trust OIDC y configuración GitHub; CI exitoso, fallo deliberado en rama desechable y recuperación; despliegue y smoke autenticado con persistencia tras restart. No se han creado recursos ni habilitado cargos.

| Control | Responsable | Evidencia local | Decisión de despliegue / siguiente acción |
| --- | --- | --- | --- |
| OPS-ACCOUNT | Mantenedor y autoridad de identidad | Política account-post: 5 POST/minuto por ruta/IP, sin cola; prueba permitido/429/partición independiente/reposición y usuario no creado. Login conserva lockoutOnFailure=false. | VERIFIED local; BLOCKED—POLICY UNDECIDED para presupuesto real, NAT, lockout, MFA y recuperación. |
| OPS-HTTP-LOG | Operador del host | Allowlist Method, Path, StatusCode, Duration; CombineLogs. Categoría Microsoft.AspNetCore.HttpLogging.HttpLoggingMiddleware en Information en Development y host aislado; sink de prueba en memoria. GET 200, POST 429 y fallo 500 capturados, con aserciones negativas de divulgación. | VERIFIED local; BLOCKED—HOST NOT SPECIFIED para sink, acceso, protección y retención desplegados. |
| OPS-PRIV / OPS-SQL | Operador de despliegue, DBA y autoridad de identidad | Usuario SQL de fixture sin login: CRUD sobre tablas de aplicación, Register real permitido, ALTER TABLE rechazado. No se usa db_owner para esa prueba. | VERIFIED para esa operación local; BLOCKED—HOST NOT SPECIFIED para identidades productivas y matriz completa de permisos. |
| OPS-SECRETS | Custodio de secretos y claves | User Secrets fuera de Git, seeding solo Development, artefactos ignorados. Cookies Identity separadas de hashes de contraseña; sesión persistió al reiniciar el proceso local con el mismo perfil. | BLOCKED—HOST NOT SPECIFIED: almacenar/cifrar/compartir key ring, acceso del servicio, rotación, TLS y proxies confiables. |
| OPS-DATA | Propietario institucional de datos/privacidad | Proyección restringida de roster; logs de acciones con IDs, outcome, trace y UTC, sin contactos, credenciales ni roster. Pruebas de rechazo y grant repetido. | VERIFIED local; BLOCKED—POLICY UNDECIDED para retención, exportación, revisión de self-grant y acceso a evidencia. |
| OPS-SUPPLY | Mantenedor de release | SDK 10.0.402; EF CLI 10.0.13; NuGet.org disponible; auditoría directa/transitiva de ambos proyectos sin vulnerabilidades reportadas. Hash de archivo Release en SOP. | VERIFIED para auditoría puntual; aprobación de promoción pendiente. Reauditar en cada release. |
| OPS-RECOVERY | DBA/backup y operadores de seguridad | COPY_ONLY de base privada; restauración separada y comparación de filas/checksums de siete tablas; destino temporal eliminado. Runbook y ejercicio de incidente documentados. | VERIFIED ensayo local; BLOCKED—POLICY UNDECIDED para RPO/RTO, custodia, frecuencia, restauración productiva y contactos. |
| OPS-TIME | Instructor / responsable de horario | Persistencia datetime2 de hora de pared e implementación heredada TimeProvider. Pruebas locales UTC−04 con límites exactos. | BLOCKED—POLICY UNDECIDED: zona, DST ambiguo/inexistente y conversión explícita de host. No reinterpretar datos como UTC. Pruebas de DST y host distinto NO EJECUTADAS sin política aprobada. |

## Configuración y activos

| Activo | Development | Producción: dueño y decisión pendiente |
| --- | --- | --- |
| ConnectionStrings:DefaultConnection | User Secrets | Operador/DBA: almacén protegido o identidad administrada; confirmar destino y cifrado sin registrar valores. |
| SeedAccounts:* | Solo User Secrets y seeding Development | Autoridad de identidad: no desplegar estas cuentas ni contraseñas de clase. |
| ASPNETCORE_ENVIRONMENT | Perfil local; Production explícito para ensayo 500 | Operador: configurar Production en mecanismo del host. |
| Zona y entrada datetime-local | Convención local heredada | Instructor: aprobar zona y DST; misma interpretación en todos los nodos. |
| Cookie Identity | HttpOnly/SameSite y transporte según opciones Identity; login no persistente | Seguridad: aprobar Secure/HTTPS-only, SameSite, expiración y renovación; verificar encabezados en proxy real. |
| Data Protection | Perfil local; reinicio observado | Custodio: ubicación persistente protegida, cifrado, permisos, respaldo/rotación y compartición entre instancias. |
| Proxy/TLS/puertos/red SQL | HTTPS localhost y LocalDB | Infraestructura: solo proxy/red conocidos; no confiar directamente en X-Forwarded-For. Limitar exposición de SQL y administración. |
| Identidad del proceso | Usuario de desarrollo | Operador: mínimo acceso a archivos, sockets, claves y logs; independiente del login SQL. |

## Separación de autoridades

| Autoridad | Necesidad CEMS | Poder que no corresponde al runtime |
| --- | --- | --- |
| SQL runtime | Lectura/escritura de Events, Categories, Registrations y tablas Identity requeridas | sa/sysadmin, db_owner, CREATE/ALTER/DROP y migraciones. |
| SQL migración/despliegue | Aplicar migraciones revisadas en ventana aprobada | Procesar solicitudes normales. Credencial separada del secreto runtime. |
| DBA/administrador de instancia | Provisionar identidades, backup/restore y red | Ser automáticamente el login de aplicación. |
| Autoridad de identidad/seguridad | Aprobar aprovisionamiento privilegiado y revisiones | No equivale a Organizer ni Administrator de CEMS. |
| Propietario de datos/privacidad | Aprobar audiencia, conservación y divulgación | No deriva de conocer una contraseña SQL. |

El ensayo de privilegios ejecuta Register usando un usuario sin login con permisos de datos explícitos y rechaza ALTER TABLE. No demuestra todos los permisos de un futuro servicio alojado: ejecutar allí registro/login, roles, categorías y demás acciones antes de aprobar el principal. sa no se configura ni usa como ejemplo. Las rotaciones y revocaciones deben quedar bajo custodios designados y fuera de commits.

El smoke del binario publicado en Production local observó Cookie HttpOnly, Secure y SameSite=Lax y acceso administrativo tras Login. No se modifican expiración/renovación institucionales ni se afirma custodia aprobada del key ring. Estas observaciones son locales, no evidencia de configuración de proxy o servicio productivos.

## Inventario de información

| Dato | Propósito/audiencia | Superficies y decisión pendiente |
| --- | --- | --- |
| DisplayName/Email | Cuenta propia, roster autorizado y gestión de cuentas Administrator | HTML, Identity SQL, respaldos y capturas: propietario de datos aprueba acceso/retención. |
| Roles y sesión | Autorizar operaciones; servidor y autoridad de roles | Tablas Identity/cookies; revisar grants y sesiones sin copiar tokens. |
| OrganizerId | Autorizar propiedad y supervisión | Eventos, vistas autorizadas y metadatos restringidos. |
| Registro usuario–Event y CreatedAt | Capacidad e inscripciones actuales | SQL, Mine y roster; no es historial inmutable. No añadir retención oculta. |
| Grants/cancelación privilegiada | Responsabilidad operativa | Logs limitados: occurred_at_utc, actor ID, acción, tipo/ID de destino, outcome y trace. No nombres, correos ni cuerpos. |
| Backup/exportación/evidencia | Recuperación o diagnóstico autorizado | Copias locales ficticias en artifacts ignorado; acceso y disposición productivos pendientes del propietario. |

La barrera de roster sigue siendo Organizer AND (owner OR Administrator). El Administrator puede otorgar Organizer, incluso a sí mismo; por tanto, no constituye separación independiente. Bloquear solo self-grant no elimina el otorgamiento a un colaborador, control de DB/identidad o cambio de código. Preservar el SRS de clase y elevar la gobernanza productiva a una autoridad independiente, con aprobación/revisión, MFA o elevación temporal si se aprueban. No se cambian estos permisos unilateralmente.

## Dependencias y promoción

Target net10.0; Identity/EF SQL/Design 10.0.13; Pkcs 9.0.21. Tests: MVC.Testing 10.0.13, TimeProvider.Testing 10.11.0, Test.Sdk 17.14.1, xUnit 2.9.3, runner 3.1.4, coverlet 6.0.4. Se revisó el listado transitivo, incluidos SqlClient 6.1.7, IdentityModel 7.7.1/8.14.0, Azure.Identity 1.17.1 y extensiones Microsoft 10.0.13. Las auditorías de ambos proyectos contra NuGet.org no reportaron vulnerabilidades; no se hicieron actualizaciones sin un hallazgo. Esto no garantiza ausencia futura de avisos: repetir auditoría y validar parches compatibles antes de otra publicación.

Host, URL, credenciales separadas, red/TLS, claves, zona/DST, políticas de datos y recuperación y aprobador no están definidos. No se ejecutan migraciones contra un destino desconocido ni se promueve el artefacto. Ver `Operations-SOP.md` y `Recovery-and-Incident-Response.md`.

### Azure SQL verification — 2026-12-02

All four migrations were applied after confirming an empty cemsdb. The separately
created cems_runtime has db_datareader/db_datawriter; db_owner, CREATE TABLE and
ALTER on dbo.Events all returned 0. Its password is protected locally by Windows
and excluded from Git. App Service secret configuration was subsequently authorized and completed;
see the dated configuration record below.

A Release binary running locally in Production with cems_runtime against Azure
SQL returned /Events 200, /Account/Login 200 and /Home/Error 500. This checks actual
catalog queries with the limited user, not authenticated remote acceptance or
hosted persistence. The initial local probe omitted the password after reusing
an opened SqlConnection.ConnectionString; the probe was corrected and repeated.
No application source change was needed for that probe failure. No sample rows
or Development users were inserted into Azure SQL.

Three explicit Puerto Rico clock tests passed, including winter/summer UTC-04
and the exact Event-start boundary with a differently configured host clock.
The initial sandbox testhost runs could not connect; execution outside the
sandbox passed the focused tests. Full Release regression passed: 144/144 tests, 0 failures/skips, 9m22s;
local TRX: test-results/CemsAzurePreparation.trx. This includes the three new
clock cases; the earlier remote CI run remains a distinct 141-test checkpoint.
### App Service configuration — 2026-12-02

Following explicit user authorization, cems-leyra now has the protected
ConnectionStrings__DefaultConnection for cems_runtime, Production environment
and CampusTimeZoneId=SA Western Standard Time. Only setting names were queried
for verification; credential values were not printed or added to Git. The
transient private settings JSON was removed after the successful CLI operation.
The SQL administrator credential is not configured in the Web App.

The SQL firewall currently permits the migration workstation only. The observed
Web App outbound addresses are 68.221.224.254 and 68.221.89.1; narrowly scoped
rules for those addresses are the next authorization checkpoint. The broad
Allow Azure services rule remains absent. CEMS has not been deployed to this
Web App, and initial Production Administrator provisioning remains undecided.

### SQL network access — 2026-12-02

After explicit user approval, the SQL server firewall now contains the two
single-address rules CemsWebAppOutbound1 (68.221.224.254) and
CemsWebAppOutbound2 (68.221.89.1), matching cems-leyra's observed outbound IPs.
The pre-existing migration-workstation rule is retained. CLI verification
returned those three rules only: no 0.0.0.0 Allow Azure services rule and no
open address range. End-to-end hosted SQL access still requires deployment
and its HTTPS acceptance checks; firewall configuration alone is not evidence
of a working hosted application.

## Production Administrator bootstrap — 2026-12-02

The user approved and executed the operator-only tool interactively. The first
attempt rejected a password missing uppercase/lowercase characters; its
transaction rolled back and all user/role counts remained zero. The tool now
validates that input before connecting and keeps its result visible instead of
terminating with an unhandled exception. Windows execution policy was not changed;
the compiled .NET executable reads the Windows-encrypted credential directly.

The subsequent execution reported success. Independent count-only SQL verification:
1 user, 2 application roles, 1 Administrator membership, 0 Organizer memberships.
No email or password is recorded here. No Development seed, Event or Category was
inserted by bootstrap. The hosted application still uses cems_runtime rather than
the administrative bootstrap credential. Role workflows and hosted login are not
yet certified by this provisioning result.

Remote CI was explicitly dispatched after the PR events did not start runs:
https://github.com/JJ-Gaby/CampusEvents/actions/runs/46932524704 (disposable
failure gate) and https://github.com/JJ-Gaby/CampusEvents/actions/runs/46932551349
(lesson-10). Both were observed in progress; final results remain pending.

## Classroom key-ring decision — 2026-12-02

The user explicitly approved the Windows App Service default persistent key
repository for this F1 classroom delivery, with operator custody and session
verification after restart. Microsoft documents the default repository as
%HOME%/ASP.NET/DataProtection-Keys, shared within the app. Data Protection does
not add encryption at rest for this default Azure repository. This is an
acknowledged classroom limitation, not an institutional security approval or
claim of encrypted key files. No paid storage, Key Vault, certificate service,
slot or alternative key repository was created. Restrict Azure configuration
and filesystem access to authorized operators; keep keys out of Git and videos.
Default key rotation is 90 days. Actual persistence and cookie behavior remain
to be verified after deployment. Do not delete keys merely to clear a login fault.

Reference: https://learn.microsoft.com/en-us/aspnet/core/security/data-protection/configuration/default-settings?view=aspnetcore-10.0

## Azure deployment observed — 2026-12-02

User-authorized PR #3 merge: 6e95c4dbec985daf87984cf2e66465d30e53618e.
CEMS Azure Deploy run 46933952033 completed successfully. Its reusable CI passed
144 tests, 0 failures/skips (9m58s), then produced its own Release ZIP:
B72FDB7DE4344485437019A152616151C432FDBCC424D0C458184290287D51AB.
OIDC authentication succeeded, the same run's ZIP deployed to cems-leyra, and the
workflow HTTPS /Events smoke test passed. No migration ran in CD.
Run: https://github.com/JJ-Gaby/CampusEvents/actions/runs/46933952033
Application: https://cems-leyra.azurewebsites.net/Events

Independent hosted GET verification returned Events/Login/Register 200, generic
Error 500 with no-store/no-cache and no tested diagnostic disclosures, nonexistent
Details 404, invalid pageSize 400, and protected Organizer/Administrator/My
Registrations routes 302 to Login. HSTS is present. Public CSS returns gzip 200
(1903 transferred content bytes) and ETag conditional GET 304, Cache-Control
no-cache. These are live HTTP observations, not proof of authenticated role
workflows or browser cache hits. No role-write or restart acceptance is claimed yet.

Azure SQL short-term retention was observed as 7 days, differential backup
interval 24 hours. This is configured policy evidence, not a remote restore test.
No backup tier, retention value or billable resource was changed by that query.

## Hosted workflow and restart verification — 2026-12-02

The user ran the private hosted verifier using the three requested verification
accounts. Its partial result records successful login, registration, Organizer
grants, secure/HttpOnly Identity cookie, category creation/duplicate refusal,
owned Draft create/edit/publish, foreign Edit/roster 404, registration/duplicate/
capacity guards, owner roster, Administrator-only denial and dual-role exception,
antiforgery refusal, Participant cancellation and Administrator cancellation.
The final Draft-deletion assertion falsely matched the deleted title in the
success notice. The verifier was corrected to inspect Event articles only.
Independent SQL read verified zero disposable Drafts, two verification Events,
one Registration, two Organizers and zero Administrators with Organizer.
The completed checks were not repeated and no duplicate data was created.

At the user's explicit request, cems-leyra was restarted with Azure CLI. A
before/after comparison of Event IDs, titles, status, owner, capacity/category
and Registration IDs, Event/User relationships and CreatedAt was identical.
Two verification Events and one Registration persisted. The hosted catalog
recovered HTTP 200 with CEMS HTML and persisted Event Details returned 200.
Private comparison snapshots are ignored artifacts, not committed evidence.
This verifies data persistence and application recovery. A pre-restart browser
login cookie was not available for replay, so session-cookie persistence across
restart remains unverified; SQL row persistence does not prove that property.

## Authentication persistence and invariant review — 2026-12-02

The user privately authenticated the session-only verifier and confirmed one
restart. Before restart, the Administrator route returned 200 and the Identity
cookie was Secure/HttpOnly. The Azure CLI restart completed. The same in-memory
cookie then obtained Administrator route 200 without another login. The verifier
saved only PASS labels; no password or cookie was persisted for this check.
Local evidence: artifacts/hosted-session-result.json (ignored).

Read-only SQL invariant review: four applied migrations, zero duplicate
(UserId,EventId) registrations, zero Events over capacity and zero disposable
verification Drafts. Repeated hosted public GET/error/authorization/static checks
passed. Configured SQL backup retention remains 7 days; no remote restore is
claimed. The cems-monthly-credit resource-group budget was created and read
back on 2026-12-02: USD 5 monthly, enabled Actual notifications at 100%
(USD 5) and 200% (USD 10), with the user-approved recipient. Email delivery
has not been tested. Alerts are not a spending cap. Actual credit balance
was not inferred from the subscription name or price estimate.
