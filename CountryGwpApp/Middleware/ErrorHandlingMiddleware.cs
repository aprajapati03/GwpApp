using System.Net;
using System.Text.Json;

namespace CountryGwpService.Middleware
{
    /// <summary>
    /// Catches unhandled exceptions and returns problem details JSON.
    /// </summary>
    public class ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
    {
        public async Task Invoke(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Unhandled exception processing {Method} {Path}", context.Request?.Method, context.Request?.Path.Value);

                var traceId = context.TraceIdentifier;
                var (status, title) = ex switch
                {
                    ArgumentException => (StatusCodes.Status400BadRequest, "Bad Request"),
                    KeyNotFoundException => (StatusCodes.Status404NotFound, "Not Found"),
                    FileNotFoundException => (StatusCodes.Status500InternalServerError, "Data Source Not Available"),
                    _ => (StatusCodes.Status500InternalServerError, "Internal Server Error")
                };

                var problem = new
                {
                    title,
                    status,
                    detail = ex.Message,
                    traceId
                };

                context.Response.ContentType = "application/json";
                context.Response.StatusCode = status;
                await context.Response.WriteAsync(JsonSerializer.Serialize(problem));
            }
        }
    }
}
