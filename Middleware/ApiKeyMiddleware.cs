using System.Net;

namespace ClienteApi.Middleware
{
    public class ApiKeyMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _configuration;
        private readonly ILogger<ApiKeyMiddleware> _logger;
        private const string API_KEY_HEADER = "X-API-Key";

        public ApiKeyMiddleware(RequestDelegate next, IConfiguration configuration, ILogger<ApiKeyMiddleware> logger)
        {
            _next = next;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Permitir acceso a endpoints de documentación sin API Key
            if (IsSwaggerEndpoint(context.Request.Path))
            {
                await _next(context);
                return;
            }

            if (!context.Request.Headers.TryGetValue(API_KEY_HEADER, out var extractedApiKey))
            {
                _logger.LogWarning("API Key no encontrada en la petición desde {RemoteIpAddress}", 
                    context.Connection.RemoteIpAddress);
                
                await HandleUnauthorizedAsync(context, "API Key requerida");
                return;
            }

            var validApiKey = _configuration["ApiSettings:ApiKey"];
            
            if (string.IsNullOrEmpty(validApiKey))
            {
                _logger.LogError("API Key no configurada en el servidor");
                await HandleUnauthorizedAsync(context, "Error de configuración del servidor");
                return;
            }

            if (!validApiKey.Equals(extractedApiKey))
            {
                _logger.LogWarning("API Key inválida proporcionada desde {RemoteIpAddress}", 
                    context.Connection.RemoteIpAddress);
                
                await HandleUnauthorizedAsync(context, "API Key inválida");
                return;
            }

            await _next(context);
        }

        private static bool IsSwaggerEndpoint(PathString path)
        {
            return path.StartsWithSegments("/swagger") || 
                   path.StartsWithSegments("/v1/swagger.json");
        }

        private static async Task HandleUnauthorizedAsync(HttpContext context, string message)
        {
            context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
            context.Response.ContentType = "application/json";

            var response = new
            {
                error = "Unauthorized",
                message = message,
                timestamp = DateTime.UtcNow
            };

            await context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(response));
        }
    }
}
