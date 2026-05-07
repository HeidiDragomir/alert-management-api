using FluentValidation;
using System.Net;
using System.Text.Json;

namespace AlertManagementAPI.Controllers.Middleware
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
            catch (ValidationException ex)
            {
                var errors = ex.Errors.Select(e => new
                {
                    e.PropertyName,
                    e.ErrorMessage
                });

                _logger.LogWarning("{Event} {@Details}", "ValidationError", new
                {
                    Errors = errors,
                    context.Request.Path
                });

                await WriteErrorResponse(context, HttpStatusCode.BadRequest, "Validation failed.", errors);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning("{Event} {@Details}", "ResourceNotFound", new
                {
                    ex.Message,
                    context.Request.Path
                });

                await WriteErrorResponse(context, HttpStatusCode.NotFound, ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning("{Event} {@Details}", "BusinessRuleViolation", new
                {
                    ex.Message,
                    context.Request.Path
                });

                await WriteErrorResponse(context, HttpStatusCode.BadRequest, ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError("{Event} {@Details}", "UnhandledException", new
                {
                    ex.Message,
                    context.Request.Path
                });

                await WriteErrorResponse(context, HttpStatusCode.InternalServerError, "An unexpected error occurred.");
            }
        }

        private static async Task WriteErrorResponse(
            HttpContext context, 
            HttpStatusCode statusCode, 
            string message,
            object? errors = null
            )
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;

            var response = new
            {
                error = message,
                details = errors
            };
            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }

    }
}
