# Lesson 10 — Ejercicios

## Comparación de despliegues

| Ruta | Recursos | Aplicación | Límites observados |
| --- | --- | --- | --- |
| Manual | Operador configura Azure | Operador publica el ZIP probado | Facilita entender cada paso; requiere registrar revisión, hash y resultado. |
| Híbrida, seleccionada | Recursos existentes y migración separada | CI produce el ZIP y CD lo publica mediante OIDC | Ejecutada: run 46992306942 correcto; 144 pruebas aprobadas y comprobación HTTPS correcta. |
| Automatizada | Infraestructura declarativa y configuración revisadas | Pipeline con validación y aprobación | No ejecutada; no se crean recursos adicionales ni identidades con permisos amplios para compararla. |
| Asistida | Cambios de automatización sujetos a revisión | Pipeline ejecuta cambios aprobados | La generación de archivos no demuestra su ejecución ni autoriza costos o privilegios. |

Se reutilizan cemsproj, cemsdb y cems-leyra. Los ejemplos net11.0 del documento
se adaptan al proyecto net10.0 existente. Basic de 5 DTU es el fallback autorizado
tras fallar la oferta gratuita; no se presenta como un recurso gratuito.

## Diagnóstico de un release bloqueado

SQL gratuito falló con ProvisioningDisabled en las regiones donde existían
servidores; Canada Central y North Central US indicaron provisioning restringido.
El fallback Basic quedó Online. Se confirmó una base vacía antes de aplicar las
cuatro migraciones y se creó cems_runtime sin db_owner ni DDL. El principal
administrativo no se configura como identidad de la aplicación.

El despliegue alojado se verificó mediante el run 46992306942. Los flujos HTTP
de roles, propiedad, inscripción, capacidad y cancelación se ejecutaron en Azure;
datos y sesión persistieron tras reiniciar. El recorrido visual completo por rol
sigue separado de esas comprobaciones HTTP; véase Project1-Traceability.

## Revisión de un cambio de infraestructura

Antes de aceptar el ejemplo declarativo de la lección se debe contrastar región,
SKU, límites gratuitos, puertos, reglas de firewall, permisos y configuración con
el inventario autorizado. No retirar useFreeLimit para hacer pasar una creación,
no ampliar Website Contributor al nivel de suscripción y no entregar credenciales
SQL a PR CI. Un what-if no estima el precio ni garantiza capacidad regional.

El camino elegido ya tiene infraestructura: no se incorpora un workflow de
provisioning sin necesidad. El CD ejecutado verifica el checksum y descarga el artefacto de CI para
ese commit y usa OIDC únicamente en main; no ejecuta migraciones con el runtime.

## Ensayo de recuperación

El ensayo local observado de backup y restauración separada está en
[Recovery-and-Incident-Response.md](Recovery-and-Incident-Response.md), con fecha
y límites originales. No se afirma una restauración de Azure que no se ejecutó.
Ante un fallo alojado: detener promoción, conservar metadatos y versión,
comprobar configuración/esquema, elegir corrección o binario compatible anterior
y repetir aceptación. Volver al binario anterior no deshace cambios de datos.
No eliminar el grupo ni resetear cemsdb para resolver un fallo del despliegue.

Se verificó el reinicio alojado con dos Events y una Registration sin cambios,
y la aceptación de la misma cookie Administrator sin iniciar sesión de nuevo.
Ejecución: https://github.com/JJ-Gaby/CampusEvents/actions/runs/46992306942.
RPO/RTO y retención institucional no se inventan.
