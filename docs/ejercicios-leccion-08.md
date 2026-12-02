# Lesson 08 — Ejercicios

## 1. Conteos en la supervisión administrativa

`AdminEventRowViewModel`, dentro de `AdminEventsViewModel.cs`, contiene los campos de cada tarjeta y `CurrentRegistrationCount`. `AdminController.Events` proyecta CategoryName, OrganizerName y `item.Registrations.Count()` con Select en la consulta SQL, ordena por StartDateTime e Id y conserva Skip/Take y los tamaños 10/25/50.

El conteo pertenece a la proyección de lectura porque deriva de las asociaciones actuales; no añade un contador mutable a Event ni una consulta independiente por tarjeta. En la base privada, las tarjetas de los eventos 8 y 9 mostraron dos inscripciones, coincidiendo con SQL. `AdminEvents_AllStatusesOwnersCountsAndPaging` verifica el conteo y paginación para tres tamaños; `AdminRoutes_RequireAdministrator` comprueba denegación para anónimo, Participant y Organizer ordinario.

## 2. Propiedad y doble rol

Se amplió `OrganizerOversight_OwnerForeignAndDualRoleScopesAreEnforced` con una segunda inscripción y Capacity 4. Comprueba ambos correos/nombres expuestos, count 2, remaining 2 y dos filas persistidas después de la lectura. Las cuentas de prueba usan el correo también como DisplayName.

La respuesta al Organizer ordinario para el EventId ajeno es 404 y no contiene el correo privado. Una sesión nueva del mismo usuario con Organizer+Administrator obtiene 200 y los dos contactos. El Participant recibe AccessDenied. `AdministratorOnly_CannotReadRegistrationContacts` comprueba por separado que Administrator sin Organizer no entra y tampoco ve el enlace privado en la supervisión.

La prueba HTTP cubre UC-006, BR-AUT-002 y FR-REG-009: cookie/rol autorizan el flujo, el predicado de Event autoriza el recurso y solo después se proyectan contactos.

## 3. Límites del nombre de categoría

`CategoryInput_BoundariesAndCanonicalName` utiliza cookie Administrator, token real y SQL Server migrado, con un fixture nuevo por caso.

| Entrada | Resultado esperado | Evidencia comprobada por el caso |
| --- | --- | --- |
| Solo tres espacios | Required; formulario sin insertar | HTTP 200, error del campo y cero Categories. |
| 101 caracteres | StringLength 100; sin insertar | HTTP 200, error del campo y cero Categories. |
| `  Technology  ` | Creación con Trim | Redirección al listado y única fila cuyo Name es `Technology`. |

Los nombres duplicados se verifican además en Create/Edit HTTP y directamente contra `IX_Categories_Name`, que rechaza variantes de mayúsculas con error SQL 2601/2627.

## 4. Borrado y referencias

`CategoryDelete_ReferencedRefusedAndUnusedSucceeds` registra los campos completos de un Event Draft que referencia Academic. Abre la confirmación GET, comprueba el aviso y compara la instantánea: no hay cambios. Envía directamente DeleteConfirmed con token válido: redirección y mensaje de categoría en uso; Category y Event sobreviven con sus campos intactos. Después borra una categoría sin referencias y vuelve a comparar el Event.

La confirmación de una categoría en uso no ofrece botón destructivo. La FK restrictiva `FK_Events_Categories_CategoryId` constituye la última protección si aparece una referencia entre la comprobación y el SaveChanges. Solo se usan bases GUID del fixture; la inspección manual de Academic en la base privada mostró el aviso y Keep Category.

## 5. Fronteras de evidencia

Ejemplo: cancelación administrativa de un Published futuro de otro propietario.

```mermaid
flowchart TD
    A[Navegador: botón, foco y formulario POST] --> B[Routing y cookie Identity]
    B --> C[Authorize Administrator]
    C --> D[Validar token antiforgery]
    D --> E[CancelEvent: buscar Event y normalizar página]
    E --> F{Published y Start mayor que reloj}
    F -->|No| G[Feedback de rechazo; sin cambios]
    F -->|Sí| H[Status Cancelled; SaveChanges SQL]
    H --> I[Redirección con page y pageSize]
    I --> J[Vista: feedback, propietario y conteo]
```

- Invocación directa del controlador: comprueba lógica de acción y resultado; no ejecuta middleware ni filtro antiforgery.
- Integración relacional: prueba SQL real, relaciones, unicidad y estado persistido; por sí sola no prueba cookies ni permisos del pipeline.
- HTTP autenticado: incluye routing, Identity, autorización, antiforgery, binding, Razor y consultas; una respuesta correcta no demuestra foco o legibilidad visual.
- Navegador: confirma nombres accesibles, teclado, feedback y disposición. En la base privada se canceló Event 9; SQL confirmó Status Cancelled, mismo OrganizerId y dos inscripciones conservadas.

No se ejecutó lector de pantalla ni evaluación institucional de privacidad. El aviso Privacy describe únicamente las reglas implementadas en esta aplicación de clase.
