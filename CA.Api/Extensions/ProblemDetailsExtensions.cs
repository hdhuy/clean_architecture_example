using CA.Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace CA.Api.Extensions;

public static class ProblemDetailsExtensions
{
    public static IResult ToHttpResult<TValue>(this Result<TValue> result, HttpContext httpContext)
    {
        if (result.IsSuccess)
        {
            return Results.Ok(result.Value);
        }

        var statusCode = ResolveStatusCode(result.Errors);
        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = ResolveTitle(statusCode),
            Type = $"https://httpstatuses.com/{statusCode}",
            Instance = httpContext.Request.Path
        };

        problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;
        problemDetails.Extensions["errors"] = result.Errors.Select(error => new
        {
            error.Code,
            error.Description
        });

        return Results.Problem(problemDetails);
    }

    private static int ResolveStatusCode(IReadOnlyCollection<Error> errors)
    {
        if (errors.Any(error => error.Code.Contains("InvalidCredentials", StringComparison.OrdinalIgnoreCase)
            || error.Code.Contains("InvalidRefreshToken", StringComparison.OrdinalIgnoreCase)))
        {
            return StatusCodes.Status401Unauthorized;
        }

        if (errors.Any(error => error.Code.Contains("Validation", StringComparison.OrdinalIgnoreCase)))
        {
            return StatusCodes.Status400BadRequest;
        }

        if (errors.Any(error => error.Code.Contains("AlreadyRegistered", StringComparison.OrdinalIgnoreCase)
            || error.Code.Contains("Conflict", StringComparison.OrdinalIgnoreCase)))
        {
            return StatusCodes.Status409Conflict;
        }

        return StatusCodes.Status400BadRequest;
    }

    private static string ResolveTitle(int statusCode)
        => statusCode switch
        {
            StatusCodes.Status401Unauthorized => "Unauthorized",
            StatusCodes.Status409Conflict => "Conflict",
            StatusCodes.Status400BadRequest => "Bad Request",
            _ => "Request failed"
        };
}
