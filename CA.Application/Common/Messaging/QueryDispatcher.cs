using System.Collections.Concurrent;
using CA.Application.Abstractions.Messaging;
using Microsoft.Extensions.DependencyInjection;

namespace CA.Application.Common.Messaging;

public sealed class QueryDispatcher : IQueryDispatcher
{
    private static readonly ConcurrentDictionary<HandlerKey, IQueryInvoker> Invokers = new();

    private readonly IServiceProvider _serviceProvider;

    public QueryDispatcher(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public Task<TResult> Send<TResult>(IQuery<TResult> query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        var invoker = Invokers.GetOrAdd(
            new HandlerKey(query.GetType(), typeof(TResult)),
            static key =>
            {
                var invokerType = typeof(QueryInvoker<,>).MakeGenericType(key.RequestType, key.ResponseType);
                return (IQueryInvoker)Activator.CreateInstance(invokerType)!;
            });

        return ((IQueryInvoker<TResult>)invoker).Invoke(query, _serviceProvider, cancellationToken);
    }

    private interface IQueryInvoker
    {
    }

    private interface IQueryInvoker<TResult> : IQueryInvoker
    {
        Task<TResult> Invoke(IQuery<TResult> query, IServiceProvider serviceProvider, CancellationToken cancellationToken);
    }

    private sealed class QueryInvoker<TQuery, TResult> : IQueryInvoker<TResult>
        where TQuery : IQuery<TResult>
    {
        public Task<TResult> Invoke(IQuery<TResult> query, IServiceProvider serviceProvider, CancellationToken cancellationToken)
        {
            var typedQuery = (TQuery)query;
            var handler = serviceProvider.GetRequiredService<IQueryHandler<TQuery, TResult>>();
            var behaviors = serviceProvider.GetServices<IApplicationPipelineBehavior<TQuery, TResult>>();

            RequestHandlerDelegate<TResult> next = token => handler.Handle(typedQuery, token);

            foreach (var behavior in behaviors.Reverse())
            {
                var current = next;
                next = token => behavior.Handle(typedQuery, current, token);
            }

            return next(cancellationToken);
        }
    }

    private readonly record struct HandlerKey(Type RequestType, Type ResponseType);
}
