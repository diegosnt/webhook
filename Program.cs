using MiWebhookApp;

var builder = WebApplication.CreateBuilder(args);

// Configurar WebhookSettings desde appsettings.json
var webhookSettings = builder.Configuration
    .GetSection("WebhookSettings")
    .Get<WebhookSettings>() ?? new WebhookSettings();

// Registrar servicios
builder.Services.AddSingleton(webhookSettings);
builder.Services.AddSingleton<WebhookSecurityService>();

var app = builder.Build();

// Endpoint del Webhook con seguridad mejorada
app.MapPost("/webhook", async (
    HttpContext context,
    WebhookSecurityService securityService,
    ILogger<Program> logger) =>
{
    try
    {
        // 1. Validar HTTPS si está configurado
        if (!securityService.ValidateHttps(context))
        {
            return Results.Json(
                new { error = "Se requiere HTTPS" },
                statusCode: 403
            );
        }

        // 2. Validar IP si hay whitelist
        if (!securityService.ValidateIpAddress(context))
        {
            return Results.Json(
                new { error = "IP no autorizada" },
                statusCode: 403
            );
        }

        // 3. Validar tamaño del payload
        var contentLength = context.Request.ContentLength ?? 0;
        if (!securityService.ValidatePayloadSize((int)contentLength))
        {
            return Results.Json(
                new { error = "Payload demasiado grande" },
                statusCode: 413
            );
        }

        // 4. Validar Content-Type
        var contentType = context.Request.ContentType;
        if (string.IsNullOrEmpty(contentType) || !contentType.Contains("application/json"))
        {
            logger.LogWarning("Content-Type inválido o no es JSON: {ContentType}", contentType);
            return Results.Json(
                new { error = "Content-Type debe ser application/json" },
                statusCode: 415
            );
        }

        // 5. Leer el payload
        using var reader = new StreamReader(context.Request.Body);
        var payload = await reader.ReadToEndAsync();

        if (string.IsNullOrWhiteSpace(payload))
        {
            return Results.Json(
                new { error = "Payload vacío" },
                statusCode: 400
            );
        }

        // 6. Validar Token (método 1: token simple)
        var token = context.Request.Headers["X-Webhook-Token"].FirstOrDefault();
        var isTokenValid = securityService.ValidateToken(token);

        // 7. Validar firma HMAC (método 2: firma criptográfica)
        var signature = context.Request.Headers["X-Webhook-Signature"].FirstOrDefault();
        var isSignatureValid = securityService.ValidateHmacSignature(payload, signature);

        // Requerir al menos uno de los dos métodos de autenticación
        if (!isTokenValid && !isSignatureValid)
        {
            logger.LogWarning("Webhook rechazado: autenticación inválida");
            return Results.Json(
                new { error = "No autorizado. Proporciona X-Webhook-Token o X-Webhook-Signature válido" },
                statusCode: 401
            );
        }

        // 8. Validar que sea JSON válido
        try
        {
            System.Text.Json.JsonDocument.Parse(payload);
        }
        catch (System.Text.Json.JsonException)
        {
            logger.LogWarning("Payload no es JSON válido");
            return Results.Json(
                new { error = "Payload debe ser JSON válido" },
                statusCode: 400
            );
        }

        // 9. Registrar el webhook recibido
        logger.LogInformation(
            "Webhook recibido correctamente - IP: {IP}, Tamaño: {Size} bytes, Método Auth: {AuthMethod}",
            context.Connection.RemoteIpAddress,
            payload.Length,
            isTokenValid ? "Token" : "HMAC"
        );

        logger.LogDebug("Contenido del webhook: {Payload}", payload);

        // 10. Aquí procesarías la lógica (Ej: guardar en DB, enviar correo, etc.)
        // TODO: Implementar procesamiento del webhook

        // 11. Responder con éxito
        return Results.Ok(new
        {
            mensaje = "Webhook recibido correctamente",
            timestamp = DateTime.UtcNow,
            payloadSize = payload.Length
        });
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error procesando webhook");
        return Results.Json(
            new { error = "Error interno del servidor" },
            statusCode: 500
        );
    }
});

// Endpoint de utilidad para generar firma HMAC (útil para pruebas)
app.MapPost("/webhook/generate-signature", (
    WebhookSecurityService securityService,
    HttpContext context) =>
{
    var payload = context.Request.Query["payload"].ToString();

    if (string.IsNullOrEmpty(payload))
    {
        return Results.BadRequest(new { error = "Proporciona un 'payload' en el query string" });
    }

    var signature = securityService.GenerateHmacSignature(payload);

    return Results.Ok(new
    {
        payload,
        signature,
        header = "X-Webhook-Signature",
        algoritmo = "HMAC-SHA256"
    });
});

app.Run();
