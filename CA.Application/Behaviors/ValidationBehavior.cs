using System.Reflection;
using System.Collections.Concurrent;
using System.Linq.Expressions;
using CA.Application.Abstractions.Messaging;
using CA.Domain.Common;
using FluentValidation;

namespace CA.Application.Behaviors;

public sealed class ValidationBehavior<TRequest, TResponse> : IApplicationPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private static readonly ConcurrentDictionary<Type, Func<Error[], TResponse>> FailureFactories = new();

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

        var factory = FailureFactories.GetOrAdd(responseType, CreateFailureFactory);
        return factory(errors);
    }

    private static Func<Error[], TResponse> CreateFailureFactory(Type responseType)
    {
        var failureMethod = responseType
            .GetMethod(nameof(Result<object>.Failure), BindingFlags.Public | BindingFlags.Static, [typeof(Error[])])
            ?? throw new InvalidOperationException($"Unable to create validation failure for {responseType.Name}.");

        var errorsParameter = Expression.Parameter(typeof(Error[]), "errors");
        var call = Expression.Call(failureMethod, errorsParameter);
        var convert = Expression.Convert(call, typeof(TResponse));
        return Expression.Lambda<Func<Error[], TResponse>>(convert, errorsParameter).Compile();
    }
}
