# Project 1 — CEMS traceability and acceptance evidence

## Current release and deployment status — 2026-12-02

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

## Current deployment checkpoint — 2026-12-02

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
