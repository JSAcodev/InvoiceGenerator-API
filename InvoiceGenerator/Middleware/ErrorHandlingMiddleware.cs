using System.Data;
using System.Net;
using System.Text.Json;

namespace InvoiceGenerator.Middleware
{
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ErrorHandlingMiddleware> _logger;

        public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        // This method is executed on EVERY request.
        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context); // Call the next middleware
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            HttpStatusCode statusCode;
            string message;
            switch (ex)
            {
                case KeyNotFoundException:
                    statusCode = HttpStatusCode.NotFound; // 404
                    message = ex.Message;
                    _logger.LogWarning(ex, "Resource not found: {Message}", ex.Message);
                    break;
                case InvalidOperationException:
                    statusCode = HttpStatusCode.Conflict; // 409
                    message = ex.Message;
                    _logger.LogWarning(ex, "Invalid operation: {Message}", ex.Message);
                    break;
                case ArgumentNullException:
                    statusCode = HttpStatusCode.BadRequest; // 400
                    message = ex.Message;
                    _logger.LogWarning(ex, "Argument null error: {Message}", ex.Message);
                    break;
                case ArgumentException:
                    statusCode = HttpStatusCode.BadRequest; // 400
                    message = ex.Message;
                    _logger.LogWarning(ex, "Argument error: {Message}", ex.Message);
                    break;
                case UnauthorizedAccessException:
                    statusCode = HttpStatusCode.Forbidden; // 403
                    message = ex.Message;
                    _logger.LogWarning(ex, "Unauthorized access: {Message}", ex.Message);
                    break;
                case InvalidConstraintException:
                    statusCode = HttpStatusCode.InternalServerError; // 500
                    message = ex.Message;
                    _logger.LogWarning(ex, "Invalid constraint: {Message}", ex.Message);
                    break;
                // Add more specific exception cases as needed
                // case ....
                default:
                    statusCode = HttpStatusCode.InternalServerError; // 500
                    message = "An unexpected error occurred.";
                    _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
                    break;
            }
            var response = new
            {
                error = message,
                statusCode = (int)statusCode,
                timestamp = DateTime.UtcNow
            };
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;
            await context.Response.WriteAsJsonAsync(JsonSerializer.Serialize(response));
        }
    }
}
