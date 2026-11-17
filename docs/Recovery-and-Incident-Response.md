# Recuperación e incidentes — CEMS

## Runbook de indisponibilidad

Ante HTTP 500, error SQL o catálogo indisponible, operador registra hora UTC, ruta/status, trace y versión del artefacto sin copiar excepción ni conexión al ticket público. Primero verifica proceso/puerto/TLS, configuración protegida y destino SQL; luego consulta logs restringidos y `__EFMigrationsHistory` con el mínimo permiso. Comparar esquema con binario antes de modificar nada. Escalar conexión/permisos/backup al DBA; error de aplicación al mantenedor; sesión/clave al custodio de identidad. No resetear bases ni conceder db_owner para resolver un síntoma.

El DBA confirma backup, antigüedad y autorización antes de restaurar a **otra base**. Comprobar integridad, Events, Registrations, usuarios/roles, Category FK e historial de migraciones. Evaluar consistencia de capacidad y revocar acceso a la copia cuando termine el ensayo. La conmutación de aplicación y cualquier pérdida aceptada requieren decisión del operador/propietario de datos. RPO (pérdida tolerable) y RTO (tiempo objetivo de servicio) están **BLOCKED—POLICY UNDECIDED**; no se inventan cifras institucionales.

## Rehearsal local observado

2026-11-17, LocalDB, base exclusivamente ficticia `CemsL05Practice_20261116`. Se ejecutó COPY_ONLY a archivo local ignorado bajo artifacts/recovery y RESTORE a `CemsL09Restore_ceedc54a91bc46d0bf92108c46740cd5`, con archivos propios separados. Comparación de COUNT y CHECKSUM_AGG/BINARY_CHECKSUM de origen/destino: Events 9, Registrations 5, AspNetUsers 5, AspNetRoles 2, AspNetUserRoles 5, Categories 4 e historial de migraciones 4; todos coincidieron. El destino temporal se eliminó; el origen no se reemplazó. Este ensayo ocurrió antes de ampliar el dataset de rendimiento a 500/2.000.

También se simuló fallo local en Home.Index, entorno Production explícito, conexión local CemsL9Err, sin credenciales productivas. HTTP 500, mensaje genérico y `no-store, no-cache`; sin texto del fallo ni detalle de conexión en HTML. Se detuvo el proceso, retiró el throw y recompiló; el diff conserva únicamente el estado 500 explícito de Error. No demuestra disponibilidad ni restore de un host productivo.

## Playbook: cuenta Administrator comprometida

Ejercicio de mesa documental del 2026-11-17: recorrido individual de decisiones; no se afirma participación ni aprobación de personas reales. Responsables nominales siguen pendientes.

| Momento lógico | Cargo responsable | Decisión/evidencia mínima |
| --- | --- | --- |
| Detección | Operador de aplicación | Correlacionar OrganizerGrant y PrivilegedRosterRead por actor/target/trace/UTC; distinguir lectura permitida por permisos de una sospecha sobre identidad. |
| Triage | Autoridad de identidad/seguridad | Confirmar titular y alcance, grants adicionales y accesos; no copiar roster al ticket. Conservar original solo en custodia restringida autorizada. |
| Contención | Autoridad de identidad y operador | Suspender/restringir cuenta y revocar sesiones/tokens mediante procedimiento aprobado; retirar grants indebidos; evaluar cookies existentes y latencia de validación. No basta con ocultar un enlace. |
| Investigación | Seguridad y DBA | Preservar metadatos limitados de forma resistente a cambios; comprobar otras cuentas elevadas, cambios de DB/código y credenciales. No conceder permisos de instancia al investigador por comodidad. |
| Divulgación | Propietario de datos/privacidad | Evaluar alcance y obligación de aviso según política real; no inventar destinatarios, conservación o plazos. |
| Recuperación | Custodios y operador | Decidir rotación/revocación de claves o credenciales expuestas, restaurar configuración legítima y accesos mínimos; comprobar la identidad del artefacto y del SQL runtime. |
| Verificación | Revisor independiente | Nueva sesión no privilegiada recibe rechazo; cuenta autorizada conserva su flujo; no grants indebidos; filas de Event/Registration y capacidad coherentes; registro del cierre y acciones pendientes. |

Una prohibición de autoasignación aislada no impide que Administrator eleve otra cuenta controlada, modifique la autoridad de identidad o actúe desde DB/deployment. Comparar con una autoridad independiente para aprovisionar/aprobar privilegios, separación de funciones, revisiones y elevación temporal aprobada. Mantener el comportamiento SRS del proyecto de clase mientras la institución decide esa gobernanza. No se notificó a terceros ni se deshabilitaron cuentas normales durante este ejercicio.
