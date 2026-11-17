# SOP — publicación y cambio de CEMS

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

Host/URL, esquema remoto, operador nominal, ventana, aprobación y smoke productivo: **BLOCKED—HOST NOT SPECIFIED**. No se ha desplegado ni enviado a GitHub.

Smoke del artefacto local, Production en HTTPS localhost:7290, base privada: Events 200, Details/500 200, css/site.css 200; Login 302 a Admin/Events y destino 200. Cookie observada con HttpOnly, Secure y SameSite=Lax. POST administrativo sin token: 400. No se ejecutan semillas Development. Proceso de ensayo detenido al terminar. Esto comprueba el candidato publicado; no certifica TLS, secretos, permisos, claves ni persistencia de un host externo.
