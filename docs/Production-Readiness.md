# Production readiness — Lesson 09

## Estado actual — 2026-12-01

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
