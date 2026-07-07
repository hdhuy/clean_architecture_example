using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CA.Infrastructure.Persistence;

public sealed class ApplicationDbContextInitializer
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ApplicationDbContextInitializer> _logger;

    public ApplicationDbContextInitializer(ApplicationDbContext context, ILogger<ApplicationDbContextInitializer> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Applies pending migrations. Keep explicit invocation in deployment/startup code.
    /// </summary>
    public async Task MigrateAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Applying database migrations");
        await _context.Database.MigrateAsync(cancellationToken).ConfigureAwait(false);
    }
}
