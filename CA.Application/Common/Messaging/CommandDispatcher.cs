using System.Collections.Concurrent;
using CA.Application.Abstractions.Messaging;
using Microsoft.Extensions.DependencyInjection;

namespace CA.Application.Common.Messaging;

public sealed class CommandDispatcher : ICommandDispatcher
{
    private static readonly ConcurrentDictionary<HandlerKey, ICommandInvoker> Invokers = new();

    private readonly IServiceProvider _serviceProvider;

    public CommandDispatcher(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public Task<TResult> Send<TResult>(ICommand<TResult> command, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        var invoker = Invokers.GetOrAdd(
            new HandlerKey(command.GetType(), typeof(TResult)),
            static key =>
            {
                var invokerType = typeof(CommandInvoker<,>).MakeGenericType(key.RequestType, key.ResponseType);
                return (ICommandInvoker)Activator.CreateInstance(invokerType)!;
            });

        return ((ICommandInvoker<TResult>)invoker).Invoke(command, _serviceProvider, cancellationToken);
    }

    private interface ICommandInvoker
    {
    }

    private interface ICommandInvoker<TResult> : ICommandInvoker
    {
        Task<TResult> Invoke(ICommand<TResult> command, IServiceProvider serviceProvider, CancellationToken cancellationToken);
    }

    private sealed class CommandInvoker<TCommand, TResult> : ICommandInvoker<TResult>
        where TCommand : ICommand<TResult>
    {
        public Task<TResult> Invoke(ICommand<TResult> command, IServiceProvider serviceProvider, CancellationToken cancellationToken)
        {
            var typedCommand = (TCommand)command;
            var handler = serviceProvider.GetRequiredService<ICommandHandler<TCommand, TResult>>();
            var behaviors = serviceProvider.GetServices<IApplicationPipelineBehavior<TCommand, TResult>>();

            RequestHandlerDelegate<TResult> next = token => handler.Handle(typedCommand, token);

            foreach (var behavior in behaviors.Reverse())
            {
                var current = next;
                next = token => behavior.Handle(typedCommand, current, token);
            }

            return next(cancellationToken);
        }
    }

    private readonly record struct HandlerKey(Type RequestType, Type ResponseType);
}
