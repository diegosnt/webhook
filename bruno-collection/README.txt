CÓMO IMPORTAR EN BRUNO
======================

1. Abre Bruno
2. Click en "Open Collection"
3. Selecciona ESTA CARPETA (bruno-collection)
4. ¡Listo! Verás 10 requests listos para usar

IMPORTANTE:
- Bruno usa archivos .bru, NO archivos JSON
- Esta carpeta contiene todo lo necesario
- Consulta BRUNO-GUIDE.md en la carpeta padre para más instrucciones

Contenido:
----------
✅ 1-Webhook-Token.bru - Prueba básica con token
✅ 2-Generar-Firma-HMAC.bru - Generador de firmas
✅ 3-Webhook-HMAC.bru - Prueba con firma HMAC
✅ 4-Error-Sin-Auth.bru - Test de error 401
✅ 5-Error-Token-Invalido.bru - Test de error 401
✅ 6-Error-Content-Type.bru - Test de error 415
✅ 7-Error-JSON-Invalido.bru - Test de error 400
✅ 8-Error-Payload-Vacio.bru - Test de error 400
✅ 9-Notificacion-Pago.bru - Caso de uso real
✅ 10-Inventario.bru - Caso de uso real

Entorno:
--------
✅ Local.bru - Variables de entorno configuradas
   - baseUrl: http://localhost:5286
   - token: mi-token-super-secreto-2024
