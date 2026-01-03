# Instrucciones para Importar en Bruno 2.15.1

## Método 1: Abrir Carpeta (Recomendado)

1. **Abre Bruno 2.15.1**

2. **Menú Superior:** Click en `Collections` → `Open Collection`

   O usa el botón `Open Collection` en la pantalla inicial

3. **Seleccionar Carpeta:**
   - Navega a: `/home/diego/Development/MiWebhookApp/bruno-collection`
   - **IMPORTANTE:** Debes seleccionar la carpeta `bruno-collection`, NO un archivo individual
   - Click en "Seleccionar carpeta" o "Select Folder"

4. **Verificar:**
   - Deberías ver "MiWebhookApp - Pruebas" en el sidebar izquierdo
   - Deberías ver 10 requests listados

## Método 2: Crear Manualmente (Si el Método 1 no funciona)

Si Bruno no detecta la colección automáticamente, puedes crear los requests manualmente:

### Request Básico de Prueba

1. En Bruno, click en `New Request`
2. Configura:
   - **Nombre:** Webhook con Token
   - **Método:** POST
   - **URL:** `http://localhost:5286/webhook`

3. **Headers Tab:**
   - Add Header: `Content-Type` = `application/json`
   - Add Header: `X-Webhook-Token` = `mi-token-super-secreto-2024`

4. **Body Tab:**
   - Selecciona tipo: `JSON`
   - Pega:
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

5. Click en `Send`

## Troubleshooting

### "No se puede abrir la colección"

Verifica que:
- Estás abriendo la **carpeta** `bruno-collection`, no un archivo
- La carpeta contiene el archivo `bruno.json`
- Los archivos `.bru` están en la carpeta

### "Formato no soportado"

Bruno espera esta estructura:
```
bruno-collection/
├── bruno.json (debe existir)
└── *.bru (archivos de requests)
```

Verifica con:
```bash
ls -la /home/diego/Development/MiWebhookApp/bruno-collection/
```

Deberías ver:
- `bruno.json` ✓
- Varios archivos `.bru` ✓

### Última Opción: Copiar a un nuevo directorio

Si nada funciona:

```bash
cd ~
mkdir -p bruno-collections
cp -r /home/diego/Development/MiWebhookApp/bruno-collection ~/bruno-collections/MiWebhookApp

# Luego en Bruno, abre: ~/bruno-collections/MiWebhookApp
```

## ¿Qué versión de Bruno tienes?

Verifica tu versión:
- Bruno → About → Version

Si tienes una versión muy antigua, considera actualizar a la más reciente.
