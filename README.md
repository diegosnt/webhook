# MiWebhookApp

Prueba de concepto para implementar un webhook receptor en ASP.NET Core.

## Descripción

Esta aplicación es un servidor webhook simple construido con .NET 10.0 que recibe peticiones POST, registra el payload recibido y responde con un mensaje de confirmación.

## Requisitos

- .NET 10.0 SDK
- Terminal o PowerShell

## Instalación y Ejecución

```bash
# Restaurar dependencias
dotnet restore

# Compilar el proyecto
dotnet build

# Ejecutar la aplicación
dotnet run
```

La aplicación se ejecutará en:
- HTTP: `http://localhost:5286`
- HTTPS: `https://localhost:7195`

## Uso

### Endpoint Principal

**POST** `/webhook`

Recibe un payload (cualquier formato) y lo registra en la consola.

### Ejemplo de Prueba

```bash
# Enviar un webhook de prueba con JSON
curl -X POST http://localhost:5286/webhook \
  -H "Content-Type: application/json" \
  -d '{"evento": "prueba", "datos": {"id": 123, "usuario": "test"}}'

# Enviar un webhook de prueba con texto plano
curl -X POST http://localhost:5286/webhook \
  -H "Content-Type: text/plain" \
  -d "Hola, este es un webhook de prueba"
```

### Respuesta Esperada

```json
{
  "mensaje": "Webhook recibido correctamente"
}
```

## Estructura del Proyecto

```
MiWebhookApp/
├── Program.cs                      # Punto de entrada y configuración del webhook
├── MiWebhookApp.csproj            # Archivo de proyecto .NET
├── appsettings.json               # Configuración de la aplicación
├── appsettings.Development.json   # Configuración de desarrollo
└── Properties/
    └── launchSettings.json        # Configuración de ejecución
```

## Implementación Actual

El webhook implementa:

- ✅ Endpoint POST en `/webhook`
- ✅ Lectura del payload del request body
- ✅ Logging en consola con timestamp
- ✅ Respuesta HTTP 200 OK

**Código Principal** (`Program.cs`):

```csharp
app.MapPost("/webhook", async (HttpContext context) =>
{
    using var reader = new StreamReader(context.Request.Body);
    var payload = await reader.ReadToEndAsync();

    Console.WriteLine("-----------------------------------------");
    Console.WriteLine($"RECIBIDO EL: {DateTime.Now}");
    Console.WriteLine($"CONTENIDO: {payload}");
    Console.WriteLine("-----------------------------------------");

    return Results.Ok(new { mensaje = "Webhook recibido correctamente" });
});
```

## Áreas de Mejora Identificadas

### 🔒 Seguridad
- [ ] Validación de firma HMAC o token secreto
- [ ] Validación de headers (Content-Type, User-Agent)
- [ ] Límite de tamaño del payload
- [ ] Validación de IP origen (whitelist)

### 🛡️ Manejo de Errores
- [ ] Try-catch para excepciones
- [ ] Validación de payload JSON
- [ ] Logging estructurado con ILogger
- [ ] Respuestas HTTP apropiadas (400, 401, 500)

### 💾 Persistencia
- [ ] Guardar webhooks en base de datos
- [ ] Registro en archivos para auditoría
- [ ] Sistema de replay de webhooks fallidos

### ⚡ Procesamiento Asíncrono
- [ ] Patrón fire-and-forget con background service
- [ ] Cola de mensajes (RabbitMQ, Azure Service Bus)
- [ ] Procesamiento batch de webhooks

### 📊 Observabilidad
- [ ] Métricas (contador de webhooks, latencia)
- [ ] Telemetría con Application Insights
- [ ] Health checks
- [ ] Structured logging

## Casos de Uso

Este webhook puede ser utilizado para:

- Recibir notificaciones de servicios externos (GitHub, Stripe, PayPal, etc.)
- Integrar sistemas mediante eventos
- Automatizar procesos basados en eventos externos
- Sincronizar datos entre aplicaciones

## Tecnologías

- **.NET 10.0** - Framework principal
- **ASP.NET Core Minimal APIs** - Configuración ligera sin controladores
- **C#** - Lenguaje de programación

## Licencia

Proyecto de prueba de concepto.
