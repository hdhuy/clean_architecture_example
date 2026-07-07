using CA.Application.Abstractions.Messaging;
using Microsoft.Extensions.Logging;

namespace CA.Application.Behaviors;

public sealed class LoggingBehavior<TRequest, TResponse> : IApplicationPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        _logger.LogInformation("Handling application request {RequestName}", requestName);

        var response = await next(cancellationToken).ConfigureAwait(false);

        _logger.LogInformation("Handled application request {RequestName}", requestName);
        return response;
    }
}
