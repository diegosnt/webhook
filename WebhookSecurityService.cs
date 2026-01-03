using System.Security.Cryptography;
using System.Text;

namespace MiWebhookApp;

public class WebhookSecurityService
{
    private readonly WebhookSettings _settings;
    private readonly ILogger<WebhookSecurityService> _logger;

    public WebhookSecurityService(WebhookSettings settings, ILogger<WebhookSecurityService> logger)
    {
        _settings = settings;
        _logger = logger;
    }

    /// <summary>
    /// Valida el token secreto del header X-Webhook-Token
    /// </summary>
    public bool ValidateToken(string? headerToken)
    {
        if (string.IsNullOrEmpty(headerToken))
        {
            _logger.LogWarning("Token no proporcionado en el header");
            return false;
        }

        var isValid = headerToken == _settings.SecretToken;

        if (!isValid)
        {
            _logger.LogWarning("Token inválido recibido");
        }

        return isValid;
    }

    /// <summary>
    /// Valida la firma HMAC-SHA256 del payload
    /// </summary>
    public bool ValidateHmacSignature(string payload, string? signatureHeader)
    {
        if (string.IsNullOrEmpty(signatureHeader))
        {
            _logger.LogWarning("Firma HMAC no proporcionada");
            return false;
        }

        try
        {
            // Calcular la firma esperada
            var expectedSignature = GenerateHmacSignature(payload);

            // Comparación segura para evitar timing attacks
            var isValid = CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(expectedSignature),
                Encoding.UTF8.GetBytes(signatureHeader)
            );

            if (!isValid)
            {
                _logger.LogWarning("Firma HMAC inválida");
            }

            return isValid;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al validar firma HMAC");
            return false;
        }
    }

    /// <summary>
    /// Genera la firma HMAC-SHA256 para un payload
    /// </summary>
    public string GenerateHmacSignature(string payload)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(_settings.HmacSecretKey));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
        return Convert.ToHexString(hash).ToLower();
    }

    /// <summary>
    /// Valida el tamaño del payload
    /// </summary>
    public bool ValidatePayloadSize(int contentLength)
    {
        if (contentLength > _settings.MaxPayloadSizeBytes)
        {
            _logger.LogWarning(
                "Payload demasiado grande: {Size} bytes (máximo: {Max} bytes)",
                contentLength,
                _settings.MaxPayloadSizeBytes
            );
            return false;
        }

        return true;
    }

    /// <summary>
    /// Valida que la conexión sea HTTPS si está configurado
    /// </summary>
    public bool ValidateHttps(HttpContext context)
    {
        if (_settings.RequireHttps && !context.Request.IsHttps)
        {
            _logger.LogWarning("Webhook rechazado: se requiere HTTPS");
            return false;
        }

        return true;
    }

    /// <summary>
    /// Valida la IP del cliente si hay whitelist configurada
    /// </summary>
    public bool ValidateIpAddress(HttpContext context)
    {
        if (_settings.AllowedIPs.Count == 0)
        {
            return true; // No hay restricción de IP
        }

        var remoteIp = context.Connection.RemoteIpAddress?.ToString();

        if (string.IsNullOrEmpty(remoteIp))
        {
            _logger.LogWarning("No se pudo determinar la IP del cliente");
            return false;
        }

        var isAllowed = _settings.AllowedIPs.Contains(remoteIp);

        if (!isAllowed)
        {
            _logger.LogWarning("IP no autorizada: {IP}", remoteIp);
        }

        return isAllowed;
    }
}
