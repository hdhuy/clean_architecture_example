using CA.Application.Abstractions.Data;
using CA.Application.Abstractions.Messaging;

namespace CA.Application.Behaviors;

public sealed class TransactionBehavior<TRequest, TResponse> : IApplicationPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ITransactionManager _transactionManager;

    public TransactionBehavior(ITransactionManager transactionManager)
    {
        _transactionManager = transactionManager;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (!typeof(TRequest).Name.EndsWith("Command", StringComparison.Ordinal))
        {
            return await next(cancellationToken).ConfigureAwait(false);
        }

        TResponse? response = default;

        await _transactionManager.ExecuteInTransactionAsync(
            async token => response = await next(token).ConfigureAwait(false),
            cancellationToken).ConfigureAwait(false);

        return response!;
    }
}
