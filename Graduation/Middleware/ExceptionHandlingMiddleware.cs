using System.Net;
using Graduation.Domain.Common;
using Newtonsoft.Json;

namespace Graduation.Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger, IHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception occurred");
            await HandleExceptionAsync(context, ex);
        }
    }

    private Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        var statusCode = exception switch
        {
            ArgumentException => (int)HttpStatusCode.BadRequest,
            UnauthorizedAccessException => (int)HttpStatusCode.Unauthorized,
            KeyNotFoundException => (int)HttpStatusCode.NotFound,
            _ => (int)HttpStatusCode.InternalServerError,
        };
        context.Response.StatusCode = statusCode;

        var userMessage = statusCode == (int)HttpStatusCode.InternalServerError && !_env.IsDevelopment()
            ? "An unexpected error occurred. Please try again later."
            : exception.Message;

        var response = ApiResponse.Failure(
            new[] { userMessage },
            "An error occurred while processing your request.");

        var json = JsonConvert.SerializeObject(response);
        return context.Response.WriteAsync(json);
    }
}
