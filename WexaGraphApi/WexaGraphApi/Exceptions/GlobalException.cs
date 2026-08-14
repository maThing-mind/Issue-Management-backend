using Microsoft.AspNetCore.Diagnostics;
using System.Net;
using System.Text.Json;

namespace WexaGraphApi.Exceptions;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        _logger.LogError(
            exception,
            "An error occurred while processing the request.");

        httpContext.Response.ContentType = "application/json";

        var response = new
        {
            message = "An unexpected error occurred."   
        };

        switch (exception)
        {


            case DatabaseUnavailableException:
                httpContext.Response.StatusCode =
                    (int)HttpStatusCode.ServiceUnavailable;

                response = new
                {
                    message = "Unable to connect to the graph database."
                };

                break;
            case KeyNotFoundException:
                httpContext.Response.StatusCode =
                    (int)HttpStatusCode.NotFound;

                response = new
                {
                    message = exception.Message
                };

                break;

            default:
                httpContext.Response.StatusCode =
                    (int)HttpStatusCode.InternalServerError;

                break;
        }

        await httpContext.Response.WriteAsync(
            JsonSerializer.Serialize(response),
            cancellationToken);

        return true;
    }
}