# Cliente API - .NET Core Web API

API REST para gestión de clientes con validación de API Key mediante middleware personalizado.

## Características

- **CRUD Completo**: Operaciones Create, Read, Update, Delete para clientes
- **Seguridad**: Middleware de validación de API Key
- **Entity Framework Core**: Acceso a datos con SQL Server
- **Documentación**: Swagger/OpenAPI integrado
- **Validaciones**: Validación de modelos y manejo de errores
- **Logging**: Sistema de logs integrado

## Estructura del Proyecto

\`\`\`
ClienteApi/
├── Controllers/
│   └── ClientesController.cs    # Controlador principal con endpoints CRUD
├── Data/
│   └── ApplicationDbContext.cs  # Contexto de Entity Framework
├── DTOs/
│   └── ClienteDto.cs           # Data Transfer Objects
├── Middleware/
│   └── ApiKeyMiddleware.cs     # Middleware de validación de API Key
├── Models/
│   └── Cliente.cs              # Modelo de entidad Cliente
├── Program.cs                  # Configuración de la aplicación
├── appsettings.json           # Configuración de producción
└── appsettings.Development.json # Configuración de desarrollo
\`\`\`

## Configuración

### 1. Base de Datos

La aplicación usa SQL Server LocalDB por defecto. La cadena de conexión se encuentra en `appsettings.json`:

\`\`\`json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ClienteApiDb;Trusted_Connection=true;MultipleActiveResultSets=true"
  }
}
\`\`\`

### 2. API Key

Configure la API Key en `appsettings.json`:

\`\`\`json
{
  "ApiSettings": {
    "ApiKey": "mi-api-key-super-secreta-2024"
  }
}
\`\`\`

## Endpoints

### Autenticación

Todos los endpoints requieren el header `X-API-Key` con una API Key válida.

### Clientes

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `/api/clientes` | Obtener todos los clientes |
| GET | `/api/clientes/{id}` | Obtener cliente por ID |
| POST | `/api/clientes` | Crear nuevo cliente |
| PUT | `/api/clientes/{id}` | Actualizar cliente completo |
| PATCH | `/api/clientes/{id}` | Actualizar cliente parcial |
| DELETE | `/api/clientes/{id}` | Eliminar cliente |

### Modelo Cliente

\`\`\`json
{
  "id": 1,
  "nombre": "Juan Pérez",
  "correoElectronico": "juan.perez@email.com",
  "telefono": "+52-555-123-4567",
  "fechaCreacion": "2024-01-15T10:30:00Z",
  "fechaActualizacion": "2024-01-16T14:20:00Z"
}
\`\`\`

## Uso

### 1. Ejecutar la aplicación

\`\`\`bash
dotnet run
\`\`\`

### 2. Acceder a Swagger

Navegue a `https://localhost:5001` para ver la documentación interactiva.

### 3. Ejemplo de petición

\`\`\`bash
curl -X GET "https://localhost:5001/api/clientes" \
  -H "X-API-Key: mi-api-key-super-secreta-2024" \
  -H "Content-Type: application/json"
\`\`\`

### 4. Crear un cliente

\`\`\`bash
curl -X POST "https://localhost:5001/api/clientes" \
  -H "X-API-Key: mi-api-key-super-secreta-2024" \
  -H "Content-Type: application/json" \
  -d '{
    "nombre": "María García",
    "correoElectronico": "maria.garcia@email.com",
    "telefono": "+52-555-987-6543"
  }'
\`\`\`

## Validaciones

- **Nombre**: Requerido, máximo 100 caracteres
- **Correo Electrónico**: Requerido, formato válido, único, máximo 150 caracteres
- **Teléfono**: Requerido, formato válido, máximo 20 caracteres

## Códigos de Respuesta

- **200 OK**: Operación exitosa
- **201 Created**: Cliente creado exitosamente
- **204 No Content**: Cliente eliminado exitosamente
- **400 Bad Request**: Datos de entrada inválidos
- **401 Unauthorized**: API Key faltante o inválida
- **404 Not Found**: Cliente no encontrado
- **409 Conflict**: Correo electrónico ya existe
- **500 Internal Server Error**: Error interno del servidor

## Seguridad

- Middleware personalizado para validación de API Key
- Validación de modelos en todos los endpoints
- Índice único en correo electrónico
- Logging de intentos de acceso no autorizados
- Manejo seguro de errores sin exposición de información sensible

## Desarrollo

### Migraciones de Entity Framework

\`\`\`bash
# Crear migración
dotnet ef migrations add InitialCreate

# Aplicar migración
dotnet ef database update
\`\`\`

### Variables de Entorno

Para producción, configure las siguientes variables de entorno:

- `ConnectionStrings__DefaultConnection`: Cadena de conexión a la base de datos
- `ApiSettings__ApiKey`: API Key para autenticación
