var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Definimos la ruta del Webhook (POST)
app.MapPost("/webhook", async (HttpContext context) =>
{
    // 1. Leer el cuerpo de la petición (Payload)
    using var reader = new StreamReader(context.Request.Body);
    var payload = await reader.ReadToEndAsync();

    // 2. Aquí procesarías la lógica (Ej: guardar en DB o enviar correo)
    Console.WriteLine("-----------------------------------------");
    Console.WriteLine($"RECIBIDO EL: {DateTime.Now}");
    Console.WriteLine($"CONTENIDO: {payload}");
    Console.WriteLine("-----------------------------------------");

    // 3. Siempre responder un 200 OK para confirmar recepción
    return Results.Ok(new { mensaje = "Webhook recibido correctamente" });
});


app.Run();
