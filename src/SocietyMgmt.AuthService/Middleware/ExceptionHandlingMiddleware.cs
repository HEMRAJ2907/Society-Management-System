using System.Net;
using System.Text.Json;
using SocietyMgmt.Shared.DTOs.Common;
using SocietyMgmt.Shared.Exceptions;

namespace SocietyMgmt.AuthService.Middleware;

/// <summary>
/// Global exception handling middleware.
/// Catches all unhandled exceptions and returns appropriate responses.
/// </summary>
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
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var response = context.Response;
        response.ContentType = "application/json";

        ApiResponse apiResponse;
        int statusCode;

        switch (exception)
        {
            case ValidationException validationEx:
                statusCode = (int)HttpStatusCode.BadRequest;
                apiResponse = ApiResponse.FailureResponse(
                    validationEx.Message,
                    validationEx.Errors?.SelectMany(e => e.Value).ToList(),
                    statusCode);
                _logger.LogWarning("Validation error: {Message}", validationEx.Message);
                break;

            case NotFoundException notFoundEx:
                statusCode = (int)HttpStatusCode.NotFound;
                apiResponse = ApiResponse.FailureResponse(notFoundEx.Message, statusCode: statusCode);
                _logger.LogWarning("Resource not found: {Message}", notFoundEx.Message);
                break;

            case UnauthorizedException unauthorizedEx:
                statusCode = (int)HttpStatusCode.Unauthorized;
                apiResponse = ApiResponse.FailureResponse(unauthorizedEx.Message, statusCode: statusCode);
                _logger.LogWarning("Unauthorized access: {Message}", unauthorizedEx.Message);
                break;

            case ForbiddenException forbiddenEx:
                statusCode = (int)HttpStatusCode.Forbidden;
                apiResponse = ApiResponse.FailureResponse(forbiddenEx.Message, statusCode: statusCode);
                _logger.LogWarning("Forbidden access: {Message}", forbiddenEx.Message);
                break;

            case DuplicateException duplicateEx:
                statusCode = (int)HttpStatusCode.Conflict;
                apiResponse = ApiResponse.FailureResponse(duplicateEx.Message, statusCode: statusCode);
                _logger.LogWarning("Duplicate resource: {Message}", duplicateEx.Message);
                break;

            case BusinessRuleException businessEx:
                statusCode = (int)HttpStatusCode.UnprocessableEntity;
                apiResponse = ApiResponse.FailureResponse(businessEx.Message, statusCode: statusCode);
                _logger.LogWarning("Business rule violation: {Message}", businessEx.Message);
                break;

            case AppException appEx:
                statusCode = appEx.StatusCode;
                apiResponse = ApiResponse.FailureResponse(appEx.Message, statusCode: statusCode);
                _logger.LogWarning("Application error: {Message}", appEx.Message);
                break;

            default:
                statusCode = (int)HttpStatusCode.InternalServerError;
                apiResponse = ApiResponse.FailureResponse(
                    "An unexpected error occurred. Please try again later.",
                    statusCode: statusCode);
                _logger.LogError(exception, "Unhandled exception: {Message}", exception.Message);
                break;
        }

        response.StatusCode = statusCode;

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        await response.WriteAsync(JsonSerializer.Serialize(apiResponse, options));
    }
}

/// <summary>
/// Extension method to add exception handling middleware
/// </summary>
public static class ExceptionHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseGlobalExceptionHandler(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<ExceptionHandlingMiddleware>();
    }
}
