# SOP — publicación y cambio de CEMS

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


## Hosted diagnostic operation — 2026-12-02

The operator is the repository/Azure owner JJ-Gaby. Application logs are stored
under App Service's private LogFiles/Application directory through the Azure
logging provider; the HTTP allowlist contains method, path, status and duration.
An actual private archive was inspected after release 4151a21 and contained
200/429/500 records without the unique login email/password canaries or
authorization/cookie/body fields. Raw archives and credentials remain ignored.

This classroom configuration uses temporary filesystem diagnostics. Microsoft
documents automatic disablement after 12 hours; it is not a long-term retention
or compliance archive. Re-enable before an approved diagnostic/evaluation window
and verify actual records. No paid Blob storage or monitoring workspace was added.
[Microsoft App Service diagnostic guidance](https://learn.microsoft.com/en-us/azure/app-service/troubleshoot-diagnostic-logs).

```powershell
az webapp log config -g cemsproj -n cems-leyra --application-logging filesystem --level information --output none
az webapp log download -g cemsproj -n cems-leyra --log-file artifacts/cems-logs.private.zip --output none
```

Keep the HTTP middleware category at Information through the protected host
setting. Restrict downloaded logs to the authorized operator and do not attach
raw archives to public issues or commits. Institutional long-term retention and
remote-restore policy remain unapproved; the local recovery rehearsal and Azure
seven-day backup setting retain their documented scopes.

The unused Vercel campus-events project was permanently deleted only after the
user's immediate confirmation. Azure resources, SQL data and GitHub were retained.
Two disposable visual users and their own rows were removed after browser checks.
Each performance fixture restored original table counts. Temporary workstation
firewall rules were removed; original approved rules were preserved.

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


## Actualización de destino — 2026-12-01

Checkpoint remoto posterior: PR #1 (lesson-09, commit 019c31a) publicada y abierta. Run 46790534778: CI exitoso, 141/141 pruebas y artefactos TRX/Release disponibles. Vercel tiene CEMS CI como Deployment Check de Production, main como rama productiva y asignación automática de dominios desactivada. Build del contenedor completado; /Events 500 por DefaultConnection ausente. Mantener promoción manual retenida y no fusionar como entrega funcional hasta resolver SQL y aceptación. Canadá Central y North Central US también restringen provisioning SQL; el usuario decidió responder otro día sobre el posible cambio a PostgreSQL. No se adaptó el proveedor ni se aplicaron migraciones remotas.

Destino actual solicitado: Vercel con integración Git directa a JJ-Gaby/CampusEvents, proyecto campus-events (CEMS), preset Container y raíz del repositorio. CI corre en pull requests y main. Vercel vuelve a compilar la revisión mediante Dockerfile.vercel; no consume el ZIP de CI ni aplica migraciones. Requerir CEMS CI en Deployment Checks antes de promoción. El reintento de cemsdb gratuita falló en los tres servidores existentes; no publicar como funcional sin base/esquema, conexión runtime, claves duraderas y aceptación verificadas. Los párrafos Azure siguientes son el historial de ese destino.

Actualización posterior: Azure CLI creó `cems-leyra` en Spain Central con Windows Free F1 y HTTPS Only. Se configuró la identidad OIDC `cems-github-deploy`, limitada a main del repositorio mediante IDs inmutables y Website Contributor solo en esta Web App, junto a los tres secretos y AZURE_WEBAPP_NAME en GitHub. El endpoint de alojamiento es https://cems-leyra.azurewebsites.net; aún no se desplegó CEMS ni se ejecutó CI/CD. El servidor SQL de España solo tiene master. La promoción sigue bloqueada por los pendientes de aplicación/base y aceptación indicados abajo.

La suscripción Azure ya existe; fallaron las bases gratuitas de Chile, Bélgica y España con ProvisioningDisabled. No hay base SQL ni URL remota verificada. Se conserva el procedimiento Azure exigido por Lesson 09. Antes de promover: resolver base SQL, migraciones con autoridad separada y runtime limitado, bootstrap Administrator, claves Data Protection, HTTPS/proxy/cookies y zona/DST. Registrar la ejecución CI/CD y el resultado remoto antes de cerrar AC-012.

Fecha: 2026-11-17. Estado: procedimiento preparado; promoción bloqueada hasta designar operador/aprobador y host. No contiene secretos ni autoriza un despliegue.

1. **Aprobar:** responsable de cambio y revisor confirman commit, evidencia de pruebas, host, ventana y responsables de recuperación. Revisar Project1-Traceability y Production-Readiness; no confundir aprobación del código con autorización sobre un servidor.
2. **Preflight:** operador confirma base/instancia, historial y lista de migraciones, compatibilidad de binario, backup recuperable y punto de recuperación. DBA entrega identidad de migración distinta del runtime. Confirmar secretos protegidos, entorno Production, TLS/proxy confiable, key ring persistente, zona/DST aprobada y logs restringidos. Si falta una condición esencial, NO-GO.
3. **Publicar:** desde checkout limpio y verificado, ejecutar `dotnet publish src/CampusEvents/CampusEvents.csproj -c Release -o artifacts/CampusEvents-Release`. Empaquetar con `tar -cf artifacts/CampusEvents-Release.tar -C artifacts/CampusEvents-Release .` y calcular SHA-256 con `Get-FileHash`. Registrar commit/digest y custodiar el mismo archivo en el almacén aprobado. artifacts no se agrega a Git.
4. **Cambiar:** operador aplica exclusivamente las migraciones revisadas por el mecanismo autorizado —script, bundle o EF CLI— y con autoridad de migración. No usar EnsureCreated ni resetear datos. Instalar el archivo aprobado, configurar valores por el host y arrancar con identidad de servicio mínima. No ejecutar semillas Development en Production.
5. **Verificar:** comprobar startup, esquema, versión, HTTPS/cookies, catálogo/Details, Login, Participant Register/Mine/Cancel, Organizer ownership/lifecycle/roster y Administrator. Utilizar datos de prueba autorizados, comparar filas antes/después, incluir un rechazo, refrescar y confirmar persistencia tras reinicio permitido. Registrar status/trace e IDs; no roster, contraseña o conexión.
6. **Responder:** ante fallo de configuración/migración/startup, detener promoción. Operador y DBA deciden volver al binario compatible anterior, corregir y redeploy o restaurar una copia separada validada. Revertir binarios no recupera filas ni deshace automáticamente una migración destructiva. Mantener evidencia mínima, escalar al dueño apropiado y revalidar el flujo antes de reabrir acceso.

## Registro de release local

Base de origen: commit Lesson 08 `5583f81`; código de publicación: rama lesson-09, commit de cierre `Lesson 09: Implemented and Verified`. Se publica solo después de retirar el fallo temporal y con la suite final verificada. El commit de cierre permite reproducir el código; la revisión de documentación posterior al empaquetado no cambia binarios.

Publicación local del 2026-11-17 completada, con restore actualizado y compilación Release correcta. Archivo `artifacts/CampusEvents-Release.tar`, 83.889.152 bytes. SHA-256: `7CBA41D29D3ED248C9CCCAF0ACBB43971513A2034340644D2FE2FF92CC3E3676`. Se generó del código revisado de lesson-09 antes del commit de cierre; ese checkpoint registra el mismo código y la documentación de evidencia. Es un candidato local, no una promoción aprobada ni una prueba de compilación bit a bit reproducible.

Estado original del 2026-11-17: host/URL, esquema remoto, operador nominal, ventana, aprobación y smoke productivo bloqueados. No se desplegó ni envió a GitHub en ese checkpoint.

Smoke del artefacto local, Production en HTTPS localhost:7290, base privada: Events 200, Details/500 200, css/site.css 200; Login 302 a Admin/Events y destino 200. Cookie observada con HttpOnly, Secure y SameSite=Lax. POST administrativo sin token: 400. No se ejecutan semillas Development. Proceso de ensayo detenido al terminar. Esto comprueba el candidato publicado; no certifica TLS, secretos, permisos, claves ni persistencia de un host externo.

## Handoff v2.6 — 2026-11-30

Plataforma indicada ahora por el MD: Azure for Students, App Service Windows .NET 10/F1 y Azure SQL Database con oferta gratuita comprobada. El usuario solicitó completar primero el trabajo local. No hay URL ni ejecución GitHub/Azure nueva; promoción **NO-GO** hasta configurar y verificar el destino.

1. Verificar suscripción, región, oferta SQL gratuita sin sobrecargos y cuota F1 antes de crear recursos en un único resource group. Si no aparece la oferta gratuita real, detenerse y obtener la alternativa aprobada.
2. Revisar `artifacts/cems-idempotent.sql`, confirmar destino/recuperación y aplicar solo con autoridad de migración separada. Crear el usuario SQL contenido runtime con lectura/escritura y sin DDL/db_owner. Permitir únicamente IP cliente migradora y outbound IPs de la Web App; mantener TLS y TrustServerCertificate=False.
3. Configurar Production y conexión runtime privada en App Service; verificar claves persistentes, zona/DST y bootstrap Administrator aprobado. No activar las semillas Development.
4. Configurar OIDC para main y los tres identificadores AZURE_CLIENT_ID, AZURE_TENANT_ID y AZURE_SUBSCRIPTION_ID como secrets GitHub; AZURE_WEBAPP_NAME como variable. No usar client secret/publish profile ni copiar la conexión SQL a Actions.
5. Cuando se retome GitHub, abrir PR de lesson-09 a main y exigir CI exitoso. Demostrar un test fallido y su reparación en rama desechable, sin mezclar el defecto. CD invoca el mismo CI y despliega el ZIP de ese run/commit solo si CI pasa; no aplica migraciones.
6. Registrar URLs de CI/CD, commit SHA, TRX, digest del ZIP, historial de migraciones y URL pública. Comprobar UC-001–UC-008, negativas, roles/ownership, refresh y persistencia tras restart/redeploy. Actualizar trazabilidad y README con resultados reales; mantener el host hasta finalizar evaluación.

Los workflows están escritos; no se declaran verificados los runners, gates ni recursos remotos. La autorización para trabajo local no se interpreta como aprobación de recursos de pago.

### Candidato local v2.6

Restore y build Release del 2026-11-30 correctos, sin warnings/errors. `dotnet publish --no-build` generó el candidato con el código de `0e90b65`; los cambios v2.6 afectan workflows, referencia y documentación, no el binario. ZIP local `artifacts/cems-release.zip`: 28.190.707 bytes, SHA-256 `D3FC3D047CD90324D165C83E63BD83E8802921F6C5119DCE03067DB3FD214F89`. No es un artefacto generado ni promovido por GitHub Actions.

Script idempotente generado y revisado: cuatro migraciones, tablas Identity/Categories/Events/Registrations, claves foráneas, unicidad UserId/EventId y nombre Category; SHA-256 `F694837360663B9CCC072B12B4DA8070ACF356FC6C3A5A020051A324433F4A06`. No se aplicó a Azure ni a la base normal. EF confirmó que no hay cambios de modelo pendientes.

Startup Production desde el directorio publicado correcto. Primer intento con contentRoot relativo duplicado falló antes de arrancar; se corrigió la invocación, sin cambios de código. Smoke final HTTPS localhost:7292, certificado local y base de práctica `CemsL05Practice_20261116`, solo lecturas: `/Events` 200, `/css/site.css` 200, `/Events/Manage` y `/Admin/Events` 302, `/Home/Error` 500 con Cache-Control no-store,no-cache. Proceso detenido tras el ensayo. Esto no acredita TLS público, login remoto ni persistencia Azure.

Suite completa Release del mismo checkpoint: 141/141 aprobados, cero fallos/omitidos, 9 min 13 s; TRX local `test-results/CemsLocal.trx`. Auditoría directa/transitiva de ambos proyectos: NuGet.org disponible, ningún paquete vulnerable reportado. Commit local solicitado por el MD: `Lesson 09: Implemented and Verified`; no se realiza push ni promoción remota en este checkpoint.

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
