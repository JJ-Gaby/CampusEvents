# Lesson 09 — Ejercicios

## 1. Regresión de autorización

Se retiró temporalmente el atributo Administrator de AdminCategories en la rama de trabajo, sin servidor expuesto y con SQL de fixture. `Hardening_AdminCategoryGuard_DeniesParticipantAndAllowsAdministrator` debía recibir AccessDenied para Participant, pero recibió 200: fallo reproducido. Se restauró exactamente el atributo; la misma prueba pasó, conservó la categoría vacía y permitió al Administrator. No se cambiaron rutas, navegación, campos ni permisos del SRS. El diff final no contiene el defecto. Evidencia before/after y suite en Project1-Traceability.

## 2. Presupuesto justo para cuentas

| Partición | Ventaja | Riesgo de abuso/falso positivo |
| --- | --- | --- |
| IP + ruta | Disponible antes de autenticarse, limita volumen y separa Login/Register | NAT del campus comparte cuota; atacante distribuido cambia IP. No confiar en X-Forwarded-For sin proxy aprobado. |
| Cuenta/username | Detecta ataque dirigido a una identidad pese a cambiar IP | Atacante consume cuota de otra persona; riesgo de enumeración o bloqueo dirigido; creación usa nombres nuevos. |
| Principal autenticado | Diferencia a usuarios reales en mutaciones posteriores | No existe antes de Login/Register; un atacante usa varias cuentas. No resuelve por sí solo los formularios públicos. |

Laboratorio: cinco POST/minuto/ruta/IP, sin cola, Retry-After y mensaje genérico «Too many attempts. Please try again later.». GET sigue disponible; una ruta/IP nueva no hereda esa cuota. La prueba usa dos permisos y ventana de dos segundos en una instancia aislada, preservando el callback de rechazo; verifica permitido, 429 con token válido, usuario no creado, ruta distinta, segunda IP ficticia y recuperación. No propone este límite como política productiva. Identity mantiene lockoutOnFailure=false para no introducir bloqueo dirigido ni cambiar las pruebas de login; institución debe decidir umbrales, MFA y recuperación.

## 3. Privilegios SQL excesivos

Runtime necesita consultas y escrituras de Identity, Events, Categories y Registrations, incluidas consultas de lock; no necesita ALTER/CREATE/DROP ni administrar instancias. Migrador recibe autoridad de esquema solo durante cambio revisado; DBA administra logins, backups y restore. CEMS Administrator es un rol web, no sa ni sysadmin. Matriz completa y responsables en Production-Readiness.

`Hardening_RuntimePrincipal_AllowsRegistrationButNotSchemaChanges` crea un usuario sin login dentro de una base GUID, concede CRUD explícito sobre las tablas requeridas, ejecuta RegistrationService bajo EXECUTE AS USER, obtiene Success y una fila; ALTER TABLE se rechaza. REVERT en finally y eliminación de la base por el fixture. No cambia los permisos del SQL o las cuentas normales. Esta prueba no sustituye la revisión de todos los flujos con el futuro principal del host.

## 4. Evidencia útil sin roster

Sustituir la captura sensible por: «2026-11-17 UTC, actor Organizer de fixture, EventId de prueba, GET /Events/Registrations/{id}, resultado 404, trace del request; no hubo escritura». Para reproducir: dos propietarios ficticios y una inscripción ficticia del segundo; sesión del primero y URL directa ajena. Cuenta dual obtiene lectura permitida; Administrator solo obtiene 403 después de su redirección; un fallo inesperado local produce 500 genérico, nunca se usa 500 para ocultar una denegación esperada.

Solo custodio de datos/seguridad aprobado puede conservar el original; no se envía a terceros ni se pega una conexión, cookie, token o lista real. Las pruebas capturan IDs/acción/outcome/trace/UTC y aserciones negativas de datos sensibles, usando exclusivamente fixtures ficticios.

## 5. Cuenta Administrator comprometida

El timeline y decisiones de operador, autoridad de identidad, DBA y propietario de privacidad están en Recovery-and-Incident-Response. Se realizó un recorrido documental individual, no una reunión con personas reales: detectar grant + roster por trace/UTC, contener cuenta/sesiones mediante procedimiento aprobado, preservar metadatos mínimos, revisar otros grants/DB/deployment, escalar divulgación al propietario, decidir rotación y verificar una sesión sin privilegios frente a una autorizada. Contactos y políticas reales siguen pendientes.

Prohibir solo self-grant no elimina elevación mediante otra cuenta controlada o autoridades DB/código. Una gobernanza independiente necesita limitar también provisión, recuperación, impersonación, deployment y DB; requiere aprobación institucional. No se altera unilateralmente el comportamiento de clase ni se deshabilitan las cuentas normales.

La extensión opcional de arquitecturas de recuperación no se implementa. El ensayo de backup/restore requerido sí se ejecutó localmente y se documentó con sus límites.
