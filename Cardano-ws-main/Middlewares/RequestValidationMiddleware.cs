using System.Text.Json;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace YourProject.Middleware
{
    public class RequestValidationMiddleware
    {
        private readonly RequestDelegate _next;

        public RequestValidationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);

                if (context.Response.StatusCode == 400 &&
                    context.Items.ContainsKey("ModelStateErrors"))
                {
                    var errors = context.Items["ModelStateErrors"];

                    context.Response.ContentType = "application/json";
                    var response = new
                    {
                        message = "Validation failed",
                        errors
                    };

                    var json = JsonSerializer.Serialize(response);
                    await context.Response.WriteAsync(json);
                }
            }
            catch (JsonException ex)
            {
                context.Response.StatusCode = 400;
                context.Response.ContentType = "application/json";
                var errorResponse = new
                {
                    message = "Invalid JSON",
                    errors = new
                    {
                        json = new[] { ex.Message }
                    }
                };
                await context.Response.WriteAsync(JsonSerializer.Serialize(errorResponse));
            }
        }
    }
}
