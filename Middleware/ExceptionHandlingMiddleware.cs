using System.Net;
using System.Text.Json;

namespace TaskManager.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (KeyNotFoundException ex)
            {
                await WriteProblemAsync(context, HttpStatusCode.NotFound, ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception");
                await WriteProblemAsync(context, HttpStatusCode.InternalServerError, "An unexpected error occurred.");
            }
        }

        private static Task WriteProblemAsync(HttpContext context, HttpStatusCode status, string detail)
        {
            context.Response.StatusCode = (int)status;
            context.Response.ContentType = "application/problem+json";

            var problem = new
            {
                status = (int)status,
                title = status.ToString(),
                detail
            };

            return context.Response.WriteAsync(JsonSerializer.Serialize(problem));
        }
    }
}
