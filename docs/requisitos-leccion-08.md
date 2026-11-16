# Lesson 08 — Requisitos y evidencia

Fecha: 2026-11-16. Rama: `lesson-08`. Checkpoint de cierre: `Lesson 08: Implemented and Verified`.

| Requisito | Implementación | Procedimiento y observación | Estado |
| --- | --- | --- | --- |
| UC-006, FR-REG-009–010 | OrganizerRegistrationViewModel, Events.Registrations y View | HTTP de propietario, ID ajeno, Participant y doble rol; extensión con dos contactos y conteos. Navegador: propio 8 muestra 2/4; ajeno 9 devuelve Not Found; doble rol ve 2/4. | VERIFIED FOR LESSON SLICE. |
| FR-ADM-001, BR-AUT-003–004 | AdminController, AdminUsersController, AdminCategoriesController | Clases protegidas por Administrator; cuatro destinos comprobados como anónimo, Participant y Organizer. Administrator solo recibe AccessDenied en la lista privada de participantes. | VERIFIED FOR LESSON SLICE. |
| FR-ADM-002, UC-007 | GrantOrganizer y RemoveOrganizer | Prueba verifica cuenta, pertenencias y Event.OrganizerId conservados; nuevas sesiones permiten/deniegan Manage. Navegador repite grant/remove con cuenta privada y sesión nueva. | VERIFIED FOR LESSON SLICE. |
| FR-ADM-003, UC-008 | Admin.Events, AdminEventRowViewModel y Razor paginado | Todos los estados y propietarios, orden estable, tamaños 10/25/50, última página y 400 para tamaño inválido. Conteos derivados en Select y contrastados con SQL. | VERIFIED FOR LESSON SLICE. |
| FR-ADM-004, FR-EVT-010, UC-008 | Admin.CancelEvent | HTTP válido, sin token, Draft/Cancelled/igualdad/pasado; compara estado y propietario. Navegador cancela Event 9 y conserva dos inscripciones y el propietario. | VERIFIED FOR LESSON SLICE. |
| FR-ADM-005–006, BR-CAT-001 | CategoryInputModel, Create/Edit y collation/índice único | HTTP de duplicados y edición sin cambio; SQL rechaza variante. Ejercicios: espacios, 101 caracteres y Trim. Navegador crea Technology y rechaza technology conservando entrada. | VERIFIED FOR LESSON SLICE. |
| FR-ADM-007, BR-CAT-002 | Delete GET/POST y FK restrictiva | GET seguro, POST de categoría referenciada rechazado y borrado de categoría libre. Instantánea completa de Event antes/después. | VERIFIED FOR LESSON SLICE. |
| FR-ACC-006, AC-006–007 | Roles y propiedad en los endpoints nuevos | Casos de varias sesiones y propiedad; no se extiende la excepción de lectura a otras mutaciones de Organizer. | PARTIAL: evidencia de este alcance; aceptación general requiere reconciliar todo el SRS. |
| AC-005, AC-009–010 | Restricciones SQL y suite acumulativa | Migración inspeccionada, consultas frescas, filtros de ejercicios y regresión heredada. | PARTIAL: escenarios críticos del alcance local. |

## Esquema y entorno

Se ejecutaron las dos consultas previas del MD en `CampusEventsDb`: cero grupos duplicados tras Trim/comparación CI y cero nombres mayores a 100 unidades UTF-16. La migración `20261116173323_EnforceCategoryNameUniqueness` cambia únicamente Categories.Name a nvarchar(100), collation `SQL_Latin1_General_CP1_CI_AS`, y crea `IX_Categories_Name` único. Down revierte índice y columna. Se conservan Identity, relaciones Registration, FK Event–Category restrictiva y constraints Event.

La migración se aplicó a Development y a la base privada de inspección. Las pruebas usan LocalDB y el fixture heredado `IsolatedSqlServerDatabase`, con bases GUID y migraciones reales; reloj fijo explícito UTC−04. No se usan las cuentas normales para mutaciones de prueba.

## Observaciones del navegador y SQL

Base privada `CemsL05Practice_20261116`, URL local `https://localhost:7187`. Cuentas distintas: owner (Organizer A), other (Organizer B), admin (Administrator solo), participant y dual (Organizer+Administrator). Son cuentas de prueba separadas de las cuatro cuentas normales del proyecto.

- Event 8, `Lesson 08 Owned Oversight`, propietario seed-organizer-001, Published, Capacity 4, dos filas. La página propia muestra ambos contactos y remaining 2.
- Event 9, `Lesson 08 Foreign Oversight`, propietario de other, Capacity 4, dos filas. Owner recibe Not Found sin contactos; dual accede. Administrator solo recibe AccessDenied.
- Administración lista nueve Events, incluidos pasado, Draft y Cancelled, sin filtro público; admin solo no ve View Registrations. La tarjeta del 9 muestra count 2. Cancel lo cambia a Cancelled y redirige preservando page=1/pageSize=10; SQL confirma propietario y ambas inscripciones conservados.
- Grant y Remove Organizer de participant se verifican con logout/login tras cada cambio. La primera sesión nueva abre Manage vacío; la segunda recibe AccessDenied. SQL final confirma cero roles elevados para esa cuenta.
- Crear `  Technology  ` muestra Technology; crear technology muestra error y mantiene el valor intentado. Category 1 Academic muestra advertencia de uso, sin botón de borrado; Keep Category vuelve al listado.
- A 390 × 844, formulario de categoría y confirmación no desbordan; Category name tiene etiqueta, Tab alcanza el botón con foco sólido, Keep Category se activa por teclado. No se ejecutó lector de pantalla.

Las comprobaciones temporales exactas, POST sin token, Category Delete efectivo, conservación del Event tras borrar una categoría libre y paginación de más de una página pertenecen a los casos HTTP/SQL de la suite. No se presentan como verificaciones de navegador. El archivo `ejercicios-leccion-08.md` detalla esos límites y el diagrama requerido.

## Ejecuciones

- `dotnet build CampusEvents.slnx --no-restore`: correcto, cero errores y advertencias (3,91 s).
- Descubrimiento con `dotnet test --no-build --list-tests`: 73 métodos, 126 casos; cada InlineData se cuenta de forma independiente.
- Filtro `OrganizerOversight_OwnerForeignAndDualRoleScopesAreEnforced|CategoryInput_BoundariesAndCanonicalName`: cuatro casos aprobados, cero fallidos u omitidos (18 s).
- `dotnet ef migrations has-pending-model-changes --no-build --project src/CampusEvents --startup-project src/CampusEvents -- --environment Development`: no hay cambios pendientes de modelo.
- SQL en la base normal: seis Events, cero Registrations y cuatro cuentas; Categories.Name conserva la collation CI especificada, longitud máxima 200 bytes de nvarchar (100 unidades UTF-16) e índice único.
- Revisión de staged: solo Lesson 08 y entregables; sin credenciales, binarios o resultados temporales. Index público, RegistrationService, Program y fixture SQL heredados no cambian.

- Suite acumulativa: 126 casos aprobados, cero fallidos y cero omitidos (7 min 46 s), con SQL Server LocalDB y migraciones reales. Revisión final de espacios sin errores.
