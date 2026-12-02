# SOP — publicación y cambio de CEMS

## Actualización de destino — 2026-12-01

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
