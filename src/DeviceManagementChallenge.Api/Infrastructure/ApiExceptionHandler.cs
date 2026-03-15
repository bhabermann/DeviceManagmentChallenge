using DeviceManagementChallenge.Application.Exceptions;
using DeviceManagementChallenge.Domain.Devices.Exceptions;

using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;

using System.Text.Json;

namespace DeviceManagementChallenge.Api.Infrastructure;

public sealed class ApiExceptionHandler(ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        logger.LogError(exception, "Request execution failed.");

        var problemDetails = exception switch
        {
            JsonException => CreateProblemDetails(httpContext, StatusCodes.Status400BadRequest, "The request payload is invalid."),
            ResourceNotFoundException => CreateProblemDetails(httpContext, StatusCodes.Status404NotFound, exception.Message),
            RequestValidationException => CreateProblemDetails(httpContext, StatusCodes.Status400BadRequest, exception.Message),
            ConcurrencyConflictException => CreateProblemDetails(httpContext, StatusCodes.Status409Conflict, exception.Message),
            DeviceDomainException => CreateProblemDetails(httpContext, StatusCodes.Status409Conflict, exception.Message),
            _ => CreateProblemDetails(httpContext, StatusCodes.Status500InternalServerError, "An unexpected error occurred.")
        };

        httpContext.Response.StatusCode = problemDetails.Status ?? StatusCodes.Status500InternalServerError;

        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
        return true;
    }

    private static ProblemDetails CreateProblemDetails(HttpContext httpContext, int statusCode, string detail) =>
        new()
        {
            Status = statusCode,
            Title = ReasonPhrases.GetReasonPhrase(statusCode),
            Detail = detail,
            Instance = httpContext.Request.Path
        };
}
