namespace MiWebhookApp;

public class WebhookSettings
{
    public string SecretToken { get; set; } = string.Empty;
    public string HmacSecretKey { get; set; } = string.Empty;
    public int MaxPayloadSizeBytes { get; set; } = 1048576; // 1 MB por defecto
    public bool RequireHttps { get; set; } = false;
    public List<string> AllowedIPs { get; set; } = new();
}
