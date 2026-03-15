using System.Text.Json;

using DeviceManagementChallenge.Api.Infrastructure;
using DeviceManagementChallenge.Application.Exceptions;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;

namespace DeviceManagementChallenge.Tests.Unit.Api;

public sealed class ApiExceptionHandlerTests
{
    [Fact]
    public async Task TryHandleAsync_WhenConcurrencyConflictOccurs_ReturnsConflictProblemDetails()
    {
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Path = "/devices/42";
        httpContext.Response.Body = new MemoryStream();

        var handler = new ApiExceptionHandler(NullLogger<ApiExceptionHandler>.Instance);

        var handled = await handler.TryHandleAsync(
            httpContext,
            new ConcurrencyConflictException("The device was modified by another request. Retry the operation."),
            CancellationToken.None);

        httpContext.Response.Body.Position = 0;
        var problemDetails = await JsonSerializer.DeserializeAsync<ProblemDetails>(httpContext.Response.Body, cancellationToken: CancellationToken.None);

        Assert.True(handled);
        Assert.Equal(StatusCodes.Status409Conflict, httpContext.Response.StatusCode);
        Assert.NotNull(problemDetails);
        Assert.Equal(StatusCodes.Status409Conflict, problemDetails!.Status);
        Assert.Equal("Conflict", problemDetails.Title);
        Assert.Equal("/devices/42", problemDetails.Instance);
    }

    [Fact]
    public async Task TryHandleAsync_WhenJsonPayloadIsInvalid_ReturnsBadRequestProblemDetails()
    {
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Path = "/devices";
        httpContext.Response.Body = new MemoryStream();

        var handler = new ApiExceptionHandler(NullLogger<ApiExceptionHandler>.Instance);

        var handled = await handler.TryHandleAsync(
            httpContext,
            new JsonException("Invalid JSON."),
            CancellationToken.None);

        httpContext.Response.Body.Position = 0;
        var problemDetails = await JsonSerializer.DeserializeAsync<ProblemDetails>(httpContext.Response.Body, cancellationToken: CancellationToken.None);

        Assert.True(handled);
        Assert.Equal(StatusCodes.Status400BadRequest, httpContext.Response.StatusCode);
        Assert.NotNull(problemDetails);
        Assert.Equal(StatusCodes.Status400BadRequest, problemDetails!.Status);
        Assert.Equal("Bad Request", problemDetails.Title);
        Assert.Equal("/devices", problemDetails.Instance);
    }
}
