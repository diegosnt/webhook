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

### Endpoints Disponibles

#### 1. **POST** `/webhook` - Endpoint principal del webhook

Recibe webhooks con autenticación y validaciones de seguridad.

**Headers requeridos:**
- `Content-Type: application/json` (obligatorio)
- `X-Webhook-Token: mi-token-super-secreto-2024` (opción 1: token simple)
- `X-Webhook-Signature: <firma-hmac>` (opción 2: firma HMAC-SHA256)

**Nota:** Debes proporcionar **al menos uno** de los dos métodos de autenticación (Token o Firma HMAC).

#### 2. **POST** `/webhook/generate-signature` - Generador de firma HMAC

Endpoint de utilidad para generar firmas HMAC para tus payloads.

**Query Parameters:**
- `payload` - El contenido JSON que quieres firmar

### Ejemplos de Prueba

#### Método 1: Usando Token Simple (Recomendado para pruebas)

```bash
curl -X POST http://localhost:5286/webhook \
  -H "Content-Type: application/json" \
  -H "X-Webhook-Token: mi-token-super-secreto-2024" \
  -d '{"evento": "prueba", "datos": {"id": 123, "usuario": "test"}}'
```

#### Método 2: Usando Firma HMAC (Más seguro para producción)

1. Primero, genera la firma para tu payload:

```bash
curl -X POST "http://localhost:5286/webhook/generate-signature?payload=%7B%22evento%22%3A%22test%22%7D"
```

2. Usa la firma en el header `X-Webhook-Signature`:

```bash
curl -X POST http://localhost:5286/webhook \
  -H "Content-Type: application/json" \
  -H "X-Webhook-Signature: <firma-generada>" \
  -d '{"evento": "test"}'
```

### Pruebas con Bruno (o Postman/Insomnia)

Importa la colección de pruebas desde la carpeta `bruno-collection/` (ver archivo `BRUNO-GUIDE.md` para instrucciones detalladas).

**Configuración rápida en Bruno:**

1. **Request 1: Webhook con Token**
   - Method: `POST`
   - URL: `http://localhost:5286/webhook`
   - Headers:
     - `Content-Type: application/json`
     - `X-Webhook-Token: mi-token-super-secreto-2024`
   - Body (JSON):
     ```json
     {
       "evento": "pedido_creado",
       "datos": {
         "orderId": 12345,
         "cliente": "Juan Pérez",
         "total": 150.50
       }
     }
     ```

2. **Request 2: Generar Firma HMAC**
   - Method: `POST`
   - URL: `http://localhost:5286/webhook/generate-signature?payload={"evento":"test"}`

3. **Request 3: Webhook con Firma HMAC**
   - Method: `POST`
   - URL: `http://localhost:5286/webhook`
   - Headers:
     - `Content-Type: application/json`
     - `X-Webhook-Signature: <copia-la-firma-del-request-2>`
   - Body (JSON):
     ```json
     {"evento":"test"}
     ```

### Respuestas HTTP

#### Éxito (200 OK)
```json
{
  "mensaje": "Webhook recibido correctamente",
  "timestamp": "2024-01-03T12:00:00Z",
  "payloadSize": 123
}
```

#### Error de Autenticación (401)
```json
{
  "error": "No autorizado. Proporciona X-Webhook-Token o X-Webhook-Signature válido"
}
```

#### Content-Type Inválido (415)
```json
{
  "error": "Content-Type debe ser application/json"
}
```

#### Payload Demasiado Grande (413)
```json
{
  "error": "Payload demasiado grande"
}
```

#### JSON Inválido (400)
```json
{
  "error": "Payload debe ser JSON válido"
}
```

## Estructura del Proyecto

```
MiWebhookApp/
├── Program.cs                      # Punto de entrada y endpoint del webhook
├── WebhookSettings.cs              # Configuración de seguridad
├── WebhookSecurityService.cs       # Servicio de validación de seguridad
├── MiWebhookApp.csproj            # Archivo de proyecto .NET
├── appsettings.json               # Configuración de la aplicación y secretos
├── appsettings.Development.json   # Configuración de desarrollo
├── bruno-collection.json          # Colección de pruebas para Bruno
└── Properties/
    └── launchSettings.json        # Configuración de ejecución
```

## Implementación Actual

El webhook implementa las siguientes características de seguridad:

### ✅ Seguridad
- ✅ Validación de token secreto (header `X-Webhook-Token`)
- ✅ Validación de firma HMAC-SHA256 (header `X-Webhook-Signature`)
- ✅ Validación de Content-Type (debe ser `application/json`)
- ✅ Límite de tamaño del payload (1 MB por defecto, configurable)
- ✅ Validación de HTTPS (opcional, configurable)
- ✅ Whitelist de IPs (opcional, configurable)

### ✅ Manejo de Errores
- ✅ Try-catch para excepciones generales
- ✅ Validación de JSON válido
- ✅ Logging estructurado con ILogger
- ✅ Respuestas HTTP apropiadas (200, 400, 401, 413, 415, 500)

### ✅ Observabilidad
- ✅ Logging estructurado con niveles (Info, Warning, Error, Debug)
- ✅ Registro de IP, tamaño de payload y método de autenticación
- ✅ Logs detallados de eventos de seguridad

## Configuración

La configuración se encuentra en `appsettings.json`:

```json
{
  "WebhookSettings": {
    "SecretToken": "mi-token-super-secreto-2024",
    "HmacSecretKey": "clave-secreta-para-hmac-sha256",
    "MaxPayloadSizeBytes": 1048576,
    "RequireHttps": false,
    "AllowedIPs": []
  }
}
```

**Parámetros:**
- `SecretToken`: Token secreto para autenticación simple
- `HmacSecretKey`: Clave secreta para generar/validar firmas HMAC
- `MaxPayloadSizeBytes`: Tamaño máximo del payload en bytes (default: 1 MB)
- `RequireHttps`: Si es `true`, rechaza conexiones HTTP (default: `false`)
- `AllowedIPs`: Lista de IPs permitidas. Si está vacía, permite todas las IPs

## Áreas de Mejora Pendientes

### 🔒 Seguridad
- [x] Validación de firma HMAC o token secreto
- [x] Validación de headers (Content-Type)
- [x] Límite de tamaño del payload
- [x] Validación de IP origen (whitelist)
- [ ] Rate limiting (límite de requests por IP/tiempo)
- [ ] Validación de User-Agent
- [ ] Rotación automática de tokens

### 🛡️ Manejo de Errores
- [x] Try-catch para excepciones
- [x] Validación de payload JSON
- [x] Logging estructurado con ILogger
- [x] Respuestas HTTP apropiadas (400, 401, 500)
- [ ] Circuit breaker para servicios externos
- [ ] Retry con backoff exponencial

### 💾 Persistencia
- [ ] Guardar webhooks en base de datos (SQLite, SQL Server, PostgreSQL)
- [ ] Registro en archivos para auditoría
- [ ] Sistema de replay de webhooks fallidos
- [ ] Histórico de webhooks recibidos

### ⚡ Procesamiento Asíncrono
- [ ] Patrón fire-and-forget con background service
- [ ] Cola de mensajes (RabbitMQ, Azure Service Bus)
- [ ] Procesamiento batch de webhooks
- [ ] Priorización de webhooks

### 📊 Observabilidad
- [x] Structured logging con ILogger
- [ ] Métricas (contador de webhooks, latencia)
- [ ] Telemetría con Application Insights o OpenTelemetry
- [ ] Health checks (`/health`)
- [ ] Dashboard de monitoreo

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
