# Project 1 — CEMS traceability and acceptance evidence

## Delivery verification checkpoint — 2026-12-02

PR #4 was merged with explicit user approval. Application commit 4151a21 passed
the full 144-test suite in Azure Deploy run 46992306942 (10m15s, zero failures
or skipped cases). CI generated the ZIP and checksum file; CD verified that
same run's ZIP before OIDC login, deployed it and passed the HTTPS check.
The downloaded Release independently matched its checksum:
1199C6A0ECEBB245B13CC2DA009E9E2CBA8F2943CF2A0DBF682C311CD4313A49.
Artifacts expire on 2026-12-16; the operator retains downloaded evidence privately.

Post-release HTTP checks passed: Events/Login/Register 200, controlled Error
500 with no-store/no-cache and no sensitive diagnostics, missing Details 404,
invalid page size 400, protected anonymous routes challenged through Login,
HSTS, gzip CSS 200 and conditional CSS 304.

The actual App Service application log archive contained the HTTP logging
category, duration and status codes 200/429/500. Six invalid logins to a new
nonexistent fictional identity produced 200,200,200,200,200,429. Neither the
unique fictional email/password canaries nor Authorization/Cookie/Set-Cookie,
request/response body fields or password assignments appeared in the inspected
application logs. The archive stays ignored; only aggregate results are retained
in artifacts/hosted-logging-result.json. This closes the earlier missing-sink gap.

Browser evidence accumulated on the deployed application: public catalog and
Administrator navigation in Edge 158.0.4370.45 and independently in Opera
141.0.6089.33. Edge showed mixed-owner Published/Cancelled oversight and Category
management. Separate disposable Organizer/Participant accounts were prepared
through Identity using operator SQL authority solely for visual fixtures; this
setup does not substitute for the separately observed protected role-grant forms.
Organizer navigation showed owned Draft/Published events, create/edit/delete,
publish/cancel and roster links. Create Event had associated labels; submitting
an incomplete form preserved its Title and focused the required Description.
Tab moved from Description to Category with visible focus. At 400x800, form,
roster, Details and My Registrations had content width 385px within 400px.
Participant navigation omitted Organizer/Administrator controls. Enter on
Register produced visible confirmation and changed current/remaining from 0/2
to 1/1. My Registrations retained the row after an actual refresh. Enter on
Cancel My Registration removed that row and displayed released-place feedback.
An attempted final Details navigation timed out, so no additional post-cancel
Details observation is claimed. Both fixture accounts, their Category, two
Events and all associated registrations were subsequently removed.

These are representative browser/keyboard observations, not an exhaustive
every-action-in-every-browser matrix or a screen-reader certification. The
complete HTTP/SQL suite and separate hosted workflow checks cover additional
business-rule and authorization boundaries.

Performance was repeated after the logging-enabled application was deployed,
using the authorized 500 Events/2,000 Registrations, one sequential HTTPS client,
one warmup and five measured full-body GETs per route:

| Route | Median ms | Maximum measured ms |
| --- | ---: | ---: |
| /Events | 161.46 | 210.54 |
| /Events?categoryId=5&page=2&pageSize=25 | 146.90 | 176.38 |
| /Events?page=3&pageSize=50 | 203.54 | 220.51 |
| /Events?search=Campus | 203.88 | 204.74 |
| /Events/Details/505 | 204.27 | 204.66 |

The approximate two-second single-user target passed. Only fixture-owned rows
were removed and all four baseline table counts were restored. Temporary
single-IP operator firewall rules were removed; only the two Web App outbound
rules and the pre-existing workstation rule remain. This repeat supersedes the
earlier performance checkpoint for the recorded application release; earlier
numbers remain historical. Raw timings are ignored artifacts.

With explicit immediate confirmation, the unused campus-events project under
Vercel team CEMS (cems6) was deleted. The dashboard returned
?projectDeleted=campus-events and an empty Projects list. This retires its old
deployments, domains and environment settings; Azure and GitHub remain intact.
No claim is made that the Vercel account or account-wide GitHub App was removed.

The final Capstone file was reviewed. Videos, captions and YouTube links remain
student deliverables and were explicitly excluded from the requested execution.
Unspecified institutional retention/governance and remote-restore approval are
recorded limitations, not invented approvals or failed application features.

## Earlier capstone review and hosted performance — 2026-12-02

The following records the preceding review stage. The delivery checkpoint above
supersedes its pending logging/deployment statements and earlier timings.

The supplied Capstone Instructions v1.2.0 (Revision 2026.11.23.1) were read
from the original Downloads file. The file is now available; earlier statements
that it could not be found are historical. Video production is excluded from
the current user request. Its two videos, readable captions, webcam and accessible
YouTube links remain student delivery requirements.

The public repository was cloned into a separate ignored directory. `dotnet
restore CampusEvents.slnx` and `dotnet build CampusEvents.slnx -c Release
--no-restore` succeeded there, with zero warnings/errors and no Production
credentials. CI run 46933952033 already demonstrates 144/144 passing tests from
GitHub checkout and a successful gated Azure deployment. The public deployed
catalog returned HTTP 200 during this review.

The user explicitly approved the temporary hosted performance test. The actual
dataset was 500 Events and 2,000 Registrations in cemsdb, including existing
rows. Five temporary identities had no password, login or role membership.
Requests used one sequential HTTPS client from the workstation to the real
Windows F1 / SQL Basic 5-DTU deployment at commit 6e95c4d, reading the entire
response. One warmup and five measured requests were made for each route.

| Route | Median (ms) | Maximum measured (ms) |
| --- | ---: | ---: |
| Public catalog | 143.38 | 272.69 |
| Event Details | 164.26 | 201.39 |
| Search | 209.73 | 275.72 |
| Category filter, page 2, size 25 | 142.42 | 172.11 |
| Page 3, size 50 | 202.47 | 217.07 |

NFR-PER-001 passed this authorized single-user classroom check against its
approximate two-second target. This measures network plus server/SQL and body
transfer, not full browser paint or a multi-user load SLA. All 30 requests
returned 200; the initial catalog warmup took 1,041.55 ms. Only fixture-owned
rows were removed in cleanup. Counts of Events, Registrations, AspNetUsers and
Categories returned to their pre-test values. Raw non-secret timings are in
ignored `artifacts/hosted-performance-result.json`.

Production logging review found the Azure application file provider missing.
`Microsoft.Extensions.Logging.AzureAppServices` 10.0.13 and
`AddAzureWebAppDiagnostics()` were added for the host's filesystem log sink.
The existing method/path/status/duration allowlist is preserved. The provider
is inactive outside Azure. No Blob service or monitoring workspace was added.
Release compilation passed, and the full-solution dependency audit reported no
known vulnerable packages. This source change still requires the gated deployment
and actual hosted log verification before its production status can be closed.

Budget cems-monthly-credit was read back from Azure: monthly resource-group
budget USD 5, Actual notifications at 100% and 200%, both enabled with the
approved recipient. They warn at USD 5/USD 10 and do not cap spending.

The logging-provider change passed Release build with zero warnings/errors and
the complete isolated relational/HTTP suite: 144 passed, zero failed/skipped,
10m31s (`test-results/CemsReleaseReview.trx`, ignored). The private hosted
verification console is a separate ignored operator tool, not a new application
endpoint or a committed project requirement.

The private remaining-workflow verifier then completed all 23 checks on the
deployed URL. Administrator Category create/edit/refresh, in-use deletion refusal,
unused Category confirmation/delete/404-after-refresh, Organizer grant/removal
and refusal after fresh login, and authenticated Logout/challenge passed.
An Organizer-only account requesting another owner's Draft Details received
404 without the Draft title; foreign Edit also returned 404. Owner-confirmed
Draft deletion was followed by a 404. Two temporary fictional accounts and their
fixture Category/Draft were removed afterward; existing named verification
accounts were untouched. Evidence: ignored artifacts/hosted-remaining-result.json.
These are actual hosted HTTP/Identity checks, separate from a complete visual
browser and keyboard acceptance pass.

Hosted public browser observations (Edge 158.0.4370.45): catalog and Details
rendered with correct Published status, capacity/current/remaining counts and
anonymous Login-to-Register guidance. Search-to-Category Tab navigation displayed
visible focus. Details rendered in DevTools responsive 400 x 800 without normal
content horizontal overflow. Full per-role browser coverage remains separate.

On that same deployed Details page, DevTools Network with cache disabled showed
the fingerprinted site.css URL returning 200, approximately 2.0 kB transferred
for an 8.8 kB decoded resource. Its public response headers showed Brotli (`br`),
Content-Length 1564, text/css, Cache-Control no-cache, ETag and Last-Modified.
Re-enabling caching and ordinary reload produced CSS 304 Not Modified with
377 B transferred, reusing the 8.8 kB resource; favicon was served from disk cache
with 0 B transferred. This distinguishes conditional revalidation from a direct
memory/disk CSS hit. No request cookies, authentication headers or private data
were copied. The earlier HTTP-client gzip measurements describe a different
negotiated encoding; the isolated cache-busting experiment did not change Azure.

Lesson 10's automated artifact-integrity gate was completed: CI writes
cems-release.sha256 alongside the ZIP in the same artifact; CD compares the
downloaded ZIP's SHA-256 before Azure login/deployment. The exact Bash block
was exercised locally with the downloaded prior Release: the correct checksum
passed and an intentionally mismatched checksum failed. No Production ZIP or
running application was altered by that isolated negative check.

Lesson 01's temporary exercises were replayed on detached historical commit
7d1e8bd in an ignored worktree, not on the current application. Its original
test passed; an intentionally incorrect expected title failed; restoring the
assertion passed again. Changing `@model string` to `@model int` produced the
expected Development 500 InvalidOperationException. Restoring the view returned
200 and the controller's title. Home/Privacy returned 200 with its Privacy
heading and shared navigation, without redirect. All temporary source changes
were restored and the test processes stopped. These are observations made on
2026-12-02, not a claim about when the original lesson exercise was performed.

## Verified Azure release — 2026-12-02

Live catalog: https://cems-leyra.azurewebsites.net/Events.
Recorded application release: 4151a21dcc9fcd9fe93ef618ee3d2aa691504191.
CI/CD: https://github.com/JJ-Gaby/CampusEvents/actions/runs/46992306942.
All 144 SQL/HTTP tests passed (zero failures/skips, 10m15s). The same run's
Release ZIP passed the automated checksum gate, OIDC deployment and HTTPS smoke.
Downloaded ZIP SHA-256 was independently verified:
1199C6A0ECEBB245B13CC2DA009E9E2CBA8F2943CF2A0DBF682C311CD4313A49.

Hosted role workflows, data/session persistence across restart, protected SQL
runtime, Puerto Rico time and safe HTTP 200/429/500 logs were verified.
Representative browser checks used Edge 158.0.4370.45 and Opera 141.0.6089.33;
Edge additionally exercised Organizer/Participant forms, keyboard and 400px
mobile layouts. Scope, measurements and limits are in Project1-Traceability.
The logging-enabled release passed the authorized 500-Event/2,000-Registration
single-client performance check; maximum measured response was 220.51 ms.
All temporary verification rows were removed. Cost alerts at USD 5/USD 10 are
configured; they do not cap spending.

The unused campus-events project in Vercel was deleted with explicit approval;
Azure and GitHub were retained. Classroom limitations remain documented:
default App Service key custody without additional Data Protection encryption
at rest, temporary filesystem diagnostics, and no claimed remote restore or
institutional-policy approval. Video production is excluded from this work;
the Capstone's two videos and reviewed captions remain student deliverables.
Earlier dated checkpoints below describe their original state.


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


Matriz de entrega por identificador: [RTM.MD](../RTM.MD). Este archivo conserva la evidencia y los checkpoints fechados de Lesson 09.

Evidencia posterior 2026-12-01: commit 019c31a publicado en lesson-09 y PR #1 abierta. Run GitHub 46790534778 aprobado: 141/141 pruebas, 0 omitidas, 9m39s; Release y TRX subidos. Vercel tiene el check CEMS CI para Production. El contenedor compiló, pero /Events devolvió 500 por DefaultConnection ausente. CI remoto ya verificado; AC-012 continúa parcial por la base y aceptación pendientes. La decisión sobre adaptar a PostgreSQL se aplazó por el usuario.

Actualización 2026-12-01: Azure for Students activado; fallaron las creaciones gratuitas de cemsdb en Chile, Bélgica y España. AC-012 y evidencia de CI/CD remoto permanecen pendientes. Ver Production-Readiness y README para el estado que sustituye las referencias históricas a ausencia de suscripción o recursos.

Verificación del 2026-12-01: build Release correcto, cero errores/advertencias (14,24 s). RTM.MD contiene los 98 identificadores únicos FR/BR/NFR/AC y UC-001–UC-008; enlaces locales verificados. No se repitió la suite acumulativa: no cambiaron controladores, servicios, modelos ni pruebas. La última ejecución de 141 casos conserva su fecha 2026-11-30.

## Estados y contexto

PLANNED: programado. DEFERRED: aplazamiento aprobado. PARTIAL: alcance o evidencia incompletos. IMPLEMENTED—UNVERIFIED: código sin comprobación correspondiente. VERIFIED FOR LESSON SLICE: comportamiento local acotado observado. FAILED: comprobación ejecutada que falló.

Lesson 09, revisión v2.5.0, 2026-11-17; Windows, net10.0, SDK 10.0.402, LocalDB, EF/Identity 10.0.13. Origen `5583f81` (Lesson 08); rama lesson-09 y checkpoint `Lesson 09: Implemented and Verified`. El MD identifica SRS v1.3.3 como aceptación aprobada y v1.4.0 como propuesta; no se presume aprobada la aclaración posterior de paginación administrativa. No se inventan requisitos SRS para controles operativos.

## Evidencia heredada con procedencia

Se conservan los documentos de requisitos/ejercicios de Lessons 02–08 con sus fechas originales. Lesson 06: 2026-11-16, commit 6b35ee5, 81 casos. Lesson 07: 2026-11-16, d8847ae, 102 casos. Lesson 08: 2026-11-16, 5583f81, 126 casos, 73 métodos. Consultar `requisitos-leccion-06.md`, `requisitos-leccion-07.md` y `requisitos-leccion-08.md`; esos resultados no se renombran como ejecuciones de Lesson 09.

La observación de bloqueo de Lesson 07 sigue fechada 2026-11-16: base privada CemsL05Practice_20261116, Event 1, holder 75, waiter 59, LCK_M_U, POST pendiente; COMMIT permitió 302 y count 1/Capacity 2. Es distinta de las diez intercalaciones nuevas del 2026-11-17. No se repitió contra un host de clase o producción.

## Matriz de aceptación

| Referencia | Implementación | Procedimiento/evidencia local de Lesson 09 | Estado y límite |
| --- | --- | --- | --- |
| UC-001, FR-SRH-001–009, AC-001 | Index/Details y EventSearchViewModel | Regresión heredada; navegador conserva Scale/Academic/25 hasta página 20; SQL filtra/ordena/pagina antes de materializar. | VERIFIED FOR LESSON SLICE local; aceptación alojada pendiente. |
| UC-002, FR-ACC-001–007, AC-002 | Identity y formularios de cuenta | Login/Logout/returnUrl heredados, POST antiforgery, limitador por ruta/IP; presupuesto, 429, nueva partición y recuperación probados. | VERIFIED FOR LESSON SLICE; política productiva pendiente. |
| UC-005, FR-EVT-001–011, BR-EVT-001–010, AC-003 | Formularios y lifecycle | Publish/Cancel/Edit/Delete usan EventWriteLock y transacción; suite conserva campos protegidos, elegibilidad y rechazos. | VERIFIED FOR LESSON SLICE. |
| UC-003–004, FR-REG-001–008, AC-004 | RegistrationService, Mine y Cancel | Register y Cancel coordinan Event; servicio/HTTP, último cupo y cancelación propia/ajena; Edge inscribe y cancela Event 500. | VERIFIED FOR LESSON SLICE. |
| BR-REG-002–004, BR-EVT-009, BR-CAT-001–002, AC-005 | FK/índices y conteos bajo lock | Pruebas relacionales existentes y diez órdenes nuevos; consulta final con contexto independiente. | VERIFIED FOR LESSON SLICE; no prueba todos los schedules posibles. |
| UC-006, FR-REG-009–010, AC-006 | Roster por Event autorizado | Owner/foreign/doble rol heredados; Administrator solo denegado y sin enlaces privados; logs sin contactos. | VERIFIED FOR LESSON SLICE. |
| UC-007–008, FR-ADM-001–007, AC-007 | Roles, Category y Admin | Suite heredada; cancelación administrativa coordinada; ejercicio reproduce y restaura guard de AdminCategories. | VERIFIED FOR LESSON SLICE. |
| NFR-REL-001, AC-008 | SQL persistido | Edge Register Event 500, refresh, reinicio contra la misma base y sesión/inscripción presentes; Cancel devuelve count 4, remaining 6. Backup/restauración privada comparada. | VERIFIED FOR LESSON SLICE; redeploy productivo NO EJECUTADO. |
| SRS §11, NFR-SEC-005, AC-009 | Error/ExceptionHandler | Fallo temporal local en Production: 500, no-store/no-cache, heading genérico, Return to Events; sin fallo/SQL/conexión en HTML. Throw retirado y build limpio. | VERIFIED FOR LESSON SLICE. |
| AC-010 | Suite SQL/HTTP acumulativa | 79 métodos, 141 casos descubiertos/ejecutados; 141 aprobados, cero fallidos/omitidos (9 min 47 s). | VERIFIED FOR LESSON SLICE. |
| NFR-SEC-001–003 | Roles/owner, Identity y antiforgery | Guard de clase y por recurso revisado; contraseñas mediante Identity, sin plaintext SQL; POST protegidos, GET de lectura. | VERIFIED FOR LESSON SLICE; gobernanza de privilegios es control separado. |
| NFR-SEC-004 | Secretos y seeding | User Secrets no staged; Development gating conservado; registros HTTP excluyen query, headers, cuerpos y credenciales. | PARTIAL: almacén/rotación/keys del host bloqueados. |
| NFR-PER-001 | Catálogo y Details | 500 Events/2.000 Registrations ficticias; HttpClient serial, duraciones abajo. | PARTIAL: datos locales construidos, sin entorno/método aprobado del instructor. |
| NFR-PER-002 | Query compuesta | No cambia filtro público ni 10/25/50; Admin conserva proyección de conteos y Skip/Take; SQL revisado. | VERIFIED FOR LESSON SLICE. |
| NFR-USA-001–004, NFR-ACC-001–003 | Razor, foco y feedback | Paginación por Enter/Shift+Tab, First con outline sólido; formularios/etiquetas heredados; 390 y 1366 px sin desbordamiento en muestras. | PARTIAL: spot checks; sin evaluación de usuarios ni lector de pantalla. |
| NFR-REL-002–003 | Rechazos atómicos y locks | Diez schedules observan un bloqueo real antes de liberar; campos/owner/count después de commit. | VERIFIED FOR LESSON SLICE. |
| NFR-COM-001–002 | Páginas responsivas | Edge 157.0.4341.60 y navegador integrado Chromium: catálogo/Details, 390×844 y 1366×768; supervisión 25 tarjetas, página 20/20. | PARTIAL: navegador integrado no acredita una segunda marca de navegador mayor; versión de su motor no expuesta. |
| AC-011 | NFR integrados | Evidencia anterior y registro operativo. | PARTIAL por compatibilidad completa, políticas y verificaciones alojadas pendientes. |
| AC-012 | Release y handoff | Publicación local y hash en SOP; sin URL de despliegue. | PARTIAL; BLOCKED—HOST NOT SPECIFIED. |
| AC-013 | README y operaciones | Prerrequisitos, secretos por nombre, migraciones, tests y Release revisados; SOP, runbook y registro operativo. | VERIFIED FOR LESSON SLICE documental/local. |

## Nuevas comprobaciones

`Hardening_ControlledWriters_RecheckLockedState` añade diez casos: Edit–Publish, Edit–Organizer Cancel, Edit–Admin Cancel, Edit–Registration Cancel y Register–Cancel, en ambos órdenes. El interceptor de prueba retiene la primera conexión tras adquirir UPDLOCK/HOLDLOCK, detecta el segundo intento y consulta sys.dm_exec_requests hasta observar espera LCK bloqueada por el holder. Timeout acotado y release en finally; tercera conexión reconsulta owner/status/start/count. El interceptor no se instala en la aplicación. Evidencia seleccionada, no demostración de linealizabilidad de todos los caminos.

`Hardening_HttpMetadata_RecordsGet429And500WithoutSensitiveValues` captura categoría HTTP en memoria y confirma Method/Path/StatusCode/Duration para 200, 429 y 500. Aserciones excluyen contraseña ficticia, cookie, token, query, correo y conexión. `Hardening_SecurityEvents_ResolveActorAndExcludeContactsAndCredentials` verifica actor resuelto por servidor, rechazo de grant duplicado distinto de success y ausencia de contactos/credenciales. El filtro de fallo está solo en tests.

Primera ejecución enfocada: 14 casos, 11 aprobados y tres fallos del código de prueba (dos usos de AbsolutePath sobre URI relativa y registro duplicado de policy en fixture). Corrección: usar helper Location y opciones independientes para ventana corta. Segunda ejecución: 15/15 aprobados (1 min 6 s), incluyendo el ensayo SQL runtime. No se ocultan las ejecuciones fallidas.

Ejercicio de autorización: guard retirado temporalmente solo para test aislado; una prueba falló como se esperaba porque Participant recibió 200. Guard restaurado: 1/1 aprobado (12 s); build posterior sin advertencias. No se ejecutó servidor con el guard retirado. Resultado de suite completa al cierre.

Suite final del 2026-11-17: 141/141 aprobados (9 min 47 s), cero fallos/omisiones; compilación sin errores ni advertencias. `has-pending-model-changes` no detectó cambios: no se crea migración en Lesson 09. La base normal conserva seis Events, cero Registrations y cuatro cuentas; versión LocalDB observada 16.0.1000.6. No se modificaron sus correos o contraseñas.

## Rendimiento local del 2026-11-17

Base privada CemsL05Practice_20261116: 500 Events, 2.000 Registrations después de preparar datos ficticios; la prueba de inscripción añadió temporalmente una fila y la retiró. Windows/LocalDB, HTTP serial con .NET HttpClient, HTTPS localhost:7187, sin carga HTTP concurrente deliberada. La suite usaba otras bases en la misma instancia; no es un servidor de producción aislado. Primer valor de cada serie tratado como warm-up.

| Ruta | Milisegundos observados |
| --- | --- |
| /Events?search=Scale&categoryId=1&pageSize=25 | 306.42, 32.22, 26.96, 29.34, 39.58, 28.11 |
| /Events/Details/500 | 17.43, 10.45, 12.22, 10.68, 9.89, 11.39 |

Publicación y smoke de Release local: correctos; digest y detalles en Operations-SOP. No se ejecutó despliegue externo. El navegador integrado Chromium es un segundo cliente de inspección, no sustituto de acreditar las dos marcas/versiones requeridas por NFR-COM-001. No se instaló un navegador adicional ni se declararon aprobadas políticas que no figuran en la lección o sesión.

Las muestras están por debajo de aproximadamente 2 s; no se extrapolan a tráfico concurrente, percentiles ni cumplimiento en un host aprobado. Edge comprobó inscripción persistida tras refresh/reinicio y cancelación posterior. Administrador solo recibió AccessDenied al roster y supervisión no mostró View Registrations. El navegador integrado conservó search/category/pageSize en última página y mostró First con foco sólido; muestras a 390 px y 1366 px sin scroll horizontal.

## Decisión operativa

Ver Production-Readiness: pendientes URL/recurso concreto, zona y DST, claves/sesión/proxy de producción, permisos desplegados, retención y objetivos de recuperación. La v2.6 especifica Azure como plataforma; su configuración y verificación siguen pendientes. No se promueve a producción ni se aprueban excepciones en nombre del instructor. Los controles OPS no sustituyen estados SRS ni crean identificadores SRS nuevos.

## Actualización Lesson 09 v2.6 — 2026-11-30

Se conserva la implementación de hardening previa. La referencia de Lessons se actualizó a v2.6. Los dos workflows se extrajeron sin cambios de los bloques YAML del MD: `.github/workflows/cems-ci.yml` y `.github/workflows/cems-deploy-azure.yml`.

| Requisito / evidencia | Artefacto y procedimiento | Estado |
| --- | --- | --- |
| AC-010, CI relacional y paquete | Windows/LocalDB; restore, build Release, suite real, TRX, publish ZIP y SHA-256 | IMPLEMENTED—GitHub NOT EXECUTED |
| AC-012, CD con gate | needs: ci; OIDC solo deploy/main; ZIP del mismo run/commit; GET HTTPS /Events | IMPLEMENTED—Azure/GitHub NOT EXECUTED |
| Rechazo de una regresión en CI | Rama desechable, assertion fallida, CI rojo y restauración con CI verde | NOT EXECUTED; trabajo remoto diferido |
| Esquema de despliegue | Script EF idempotente local en artifacts; no aplica migraciones | Preparación local; esquema Azure NOT EXECUTED |
| AC-008 / AC-012, persistencia remota | Prueba autenticada y restart/redeploy sobre URL Azure | NOT EXECUTED; falta destino configurado |
| AC-013, handoff | README y SOP describen workflows, configuración, separación SQL/OIDC y pendientes | IMPLEMENTED documental |

El usuario indicó completar el trabajo local primero. No se han creado recursos Azure, enviado cambios a GitHub ni atribuido éxito remoto a pruebas locales. Los resultados del checkpoint anterior conservan sus fechas y contexto; no se convierten en evidencia de v2.6 ejecutada en GitHub.

Verificación local v2.6: restore correcto, Release build sin warnings/errors, auditoría NuGet directa/transitiva de ambos proyectos sin paquetes vulnerables reportados por NuGet.org, script idempotente generado y revisado, EF sin cambios de modelo pendientes. Ambos YAML coinciden exactamente con sus bloques en el MD. Publicación y smoke HTTPS locales completados; digest, contexto y respuestas en Operations-SOP. La comparación literal con el MD no sustituye una ejecución real en Actions.

Suite acumulada local del 2026-11-30: **141/141 aprobados, cero fallos, cero omitidos, duración 9 min 13 s**. Comando: `dotnet test tests/CampusEvents.Tests/CampusEvents.Tests.csproj -c Release --no-build --logger "trx;LogFileName=CemsLocal.trx" --results-directory test-results`. TRX local ignorado: `test-results/CemsLocal.trx`. SQL Server LocalDB con bases aisladas del fixture; no es un run de GitHub Actions ni una prueba de Azure SQL.

## Lesson 09 v4.0.0 verification — 2026-12-02

Release build/publish passed with zero warnings/errors. Full SQL/HTTP suite:
144 passed, 0 failed/skipped, 8m38s; local evidence
`test-results/CemsLesson09Final.trx`. This run includes the explicit campus
clock and endpoint-based static serving changes; it is distinct from the earlier
remote 141-test CI checkpoint.

Production local HTTP against Azure SQL with cems_runtime: /Events 200,
/Account/Login 200, /Home/Error 500. CSS query fingerprint:
`b-vAu4DeTky0AN4QcCpmvvJkPlO9m0939ZJERX4Di1I`; gzip 1919 bytes,
Cache-Control no-cache, ETag and conditional GET 304. In an isolated source copy,
a harmless CSS comment changed its fingerprint to
`Vv3cOJ2qM-te_uqBGGiiw40NrZiJALuJbQHNLTK18Kw`, gzip 1955 bytes and a
different ETag. Unchanged favicon content retained its SHA-256. Neither the
comment nor the isolated build is added to source or deployed. These HTTP-client
checks do not claim browser memory/disk cache behavior or deployed performance.

CI failure-gate exercise is isolated in draft PR #2:
https://github.com/JJ-Gaby/CampusEvents/pull/2. Commits 039d748 and 2ad7979
contain an intentional failing assertion and synchronization respectively.
No new Actions run has yet been observed; no red/green evidence is claimed.
The branch must not be merged, and is separate from the Release working tree.

The user approved initial Administrator provisioning. A .NET console program
reads the Windows-protected credential directly; it does not require changing
PowerShell execution policy. Its build, missing-credential refusal and empty-email
refusal after decrypting the credential are verified. Actual account creation
and subsequent hosted role acceptance remain pending.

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

## Remote CI failure/recovery and Release evidence — 2026-12-02

- Deliberate failure: run 46932524704, commit 2ad7979, 1 expected failure,
  141 passes, 0 skipped. The named ControlledFailureDemonstratesCiGate assertion
  caused the failure. TRX upload succeeded; publish, ZIP and Release upload were
  skipped. https://github.com/JJ-Gaby/CampusEvents/actions/runs/46932524704
- Recovery: run 46933816218, commit a7bcbee, 141/141 passed (9m36s). Release
  publication succeeded. ZIP SHA-256:
  66430B19652DD5A3D44BC85A666FD8AF38E02B7AEBC713E24E091FA0D45D7622.
  https://github.com/JJ-Gaby/CampusEvents/actions/runs/46933816218
- PR #2 was closed without merge; the exercise branch remains for inspection.
  Its original baseline has 141 tests and is separate from the selected release.
- Selected branch Release: run 46932792220, commit 9449b62, 144/144 passed
  (9m32s), 0 failures/skips. The downloaded inner cems-release.zip was locally
  hashed and matched A62EDA1AD8D63D0B30447F6872696AAF81AE563BB71833D8DA646BA25894DEFA.
  https://github.com/JJ-Gaby/CampusEvents/actions/runs/46932792220
- The user explicitly authorized merging PR #3 and initiating Azure deployment.
  It was merged as 6e95c4dbec985daf87984cf2e66465d30e53618e. Deployment workflow
  46933952033 runs CI again before OIDC deployment of its own ZIP; that run's
  result and digest are separate from the branch Release above.

## Browser observations — local Release, 2026-12-02

Edge 158.0.4370.45 and Opera 141.0.6089.33 both rendered the anonymous Events
page and its empty-state message using the real Azure SQL runtime connection.
Local HTTP URL: 127.0.0.1:5298/Events. No role login or public Azure browser
acceptance is implied. Edge showed Search, Category, page-size, Apply and Clear;
Tab moved visible focus from Search to Category. At emulated 400x800 the form
stacked within the viewport with visible controls; desktop widths were also
observed. Opera displayed the public controls at its desktop window width.
Edge Network showed the public query-fingerprinted site.css, 8.8 kB resource
size and 299 B transferred during a revalidation observation. The detail header
inspection was interrupted by user input; no browser header/cache-hit result is
invented. HTTP-client gzip/ETag/304 and isolated cache-busting evidence remains
separately recorded. Full per-role keyboard, browser and deployed checks remain
pending until actual execution.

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
