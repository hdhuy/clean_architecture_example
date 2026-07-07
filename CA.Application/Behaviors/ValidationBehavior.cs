using System.Reflection;
using CA.Domain.Common;
using FluentValidation;
using MediatR;

namespace CA.Application.Behaviors;

public sealed class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (!_validators.Any())
        {
            return await next(cancellationToken).ConfigureAwait(false);
        }

        var context = new ValidationContext<TRequest>(request);
        var validationResults = await Task.WhenAll(
            _validators.Select(validator => validator.ValidateAsync(context, cancellationToken))).ConfigureAwait(false);

        var errors = validationResults
            .SelectMany(result => result.Errors)
            .Where(failure => failure is not null)
            .Select(failure => Error.Validation(failure.ErrorCode, failure.ErrorMessage))
            .ToArray();

        if (errors.Length == 0)
        {
            return await next(cancellationToken).ConfigureAwait(false);
        }

        return CreateFailureResponse(errors);
    }

    private static TResponse CreateFailureResponse(Error[] errors)
    {
        var responseType = typeof(TResponse);

        if (!responseType.IsGenericType || responseType.GetGenericTypeDefinition() != typeof(Result<>))
        {
            throw new ValidationException(errors.Select(error => new FluentValidation.Results.ValidationFailure(error.Code, error.Description)));
        }

        var failure = responseType
            .GetMethod(nameof(Result<object>.Failure), BindingFlags.Public | BindingFlags.Static, [typeof(Error[])])
            ?.Invoke(null, [errors]);

        return failure is TResponse response
            ? response
            : throw new InvalidOperationException($"Unable to create validation failure for {responseType.Name}.");
    }
}
