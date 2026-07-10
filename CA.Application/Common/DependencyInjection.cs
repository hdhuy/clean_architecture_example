using System.Reflection;
using CA.Application.Abstractions.Messaging;
using CA.Application.Behaviors;
using CA.Application.Common.Messaging;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace CA.Application.Common;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        services.AddScoped<ICommandDispatcher, CommandDispatcher>();
        services.AddScoped<IQueryDispatcher, QueryDispatcher>();

        services.AddScoped(typeof(IApplicationPipelineBehavior<,>), typeof(LoggingBehavior<,>));
        services.AddScoped(typeof(IApplicationPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        services.AddScoped(typeof(IApplicationPipelineBehavior<,>), typeof(PerformanceBehavior<,>));
        services.AddScoped(typeof(IApplicationPipelineBehavior<,>), typeof(TransactionBehavior<,>));

        services.RegisterHandlersFromAssembly(assembly);

        services.AddValidatorsFromAssembly(assembly, includeInternalTypes: true);

        return services;
    }

    private static void RegisterHandlersFromAssembly(this IServiceCollection services, Assembly assembly)
    {
        var handlerTypes = assembly
            .DefinedTypes
            .Where(type => type is { IsAbstract: false, IsInterface: false })
            .Select(type => type.AsType());

        foreach (var handlerType in handlerTypes)
        {
            var handlerInterfaces = handlerType
                .GetInterfaces()
                .Where(type => type.IsGenericType
                    && (type.GetGenericTypeDefinition() == typeof(ICommandHandler<,>)
                        || type.GetGenericTypeDefinition() == typeof(IQueryHandler<,>)
                        || type.GetGenericTypeDefinition() == typeof(IDomainEventHandler<>)));

            foreach (var handlerInterface in handlerInterfaces)
            {
                services.AddScoped(handlerInterface, handlerType);
            }
        }
    }
}
