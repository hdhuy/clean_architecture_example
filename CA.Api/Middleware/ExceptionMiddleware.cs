using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CA.Api.Middleware;

public sealed class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context).ConfigureAwait(false);
        }
        catch (ValidationException exception)
        {
            await WriteValidationProblemAsync(context, exception).ConfigureAwait(false);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            //_logger.LogError(exception, "DbUpdateConcurrencyException exception while processing {Method} {Path}", context.Request.Method, context.Request.Path);
            //await WriteProblemAsync(context, StatusCodes.Status500InternalServerError, "An DbUpdateConcurrencyException error occurred.").ConfigureAwait(false);
            Console.WriteLine(ex.Message);

            foreach (var entry in ex.Entries)
            {
                Console.WriteLine(entry.Entity.GetType().Name);
            }

            throw;
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Unhandled exception while processing {Method} {Path}", context.Request.Method, context.Request.Path);
            await WriteProblemAsync(context, StatusCodes.Status500InternalServerError, "An unexpected error occurred.").ConfigureAwait(false);
        }
    }

    private static Task WriteValidationProblemAsync(HttpContext context, ValidationException exception)
    {
        var problemDetails = new ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Validation failed",
            Instance = context.Request.Path
        };

        problemDetails.Extensions["traceId"] = context.TraceIdentifier;
        problemDetails.Extensions["errors"] = exception.Errors.Select(error => new
        {
            error.PropertyName,
            error.ErrorMessage,
            error.ErrorCode
        });

        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        return context.Response.WriteAsJsonAsync(problemDetails);
    }

    private static Task WriteProblemAsync(HttpContext context, int statusCode, string title)
    {
        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Instance = context.Request.Path
        };

        problemDetails.Extensions["traceId"] = context.TraceIdentifier;

        context.Response.StatusCode = statusCode;
        return context.Response.WriteAsJsonAsync(problemDetails);
    }
}
