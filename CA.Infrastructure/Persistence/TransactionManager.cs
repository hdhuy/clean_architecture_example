using CA.Application.Abstractions.Data;
using Microsoft.EntityFrameworkCore;

namespace CA.Infrastructure.Persistence;

public sealed class TransactionManager : ITransactionManager
{
    private readonly ApplicationDbContext _context;

    public TransactionManager(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task ExecuteInTransactionAsync(Func<CancellationToken, Task> operation, CancellationToken cancellationToken)
    {
        if (_context.Database.CurrentTransaction is not null)
        {
            await operation(cancellationToken).ConfigureAwait(false);
            return;
        }

        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await operation(cancellationToken).ConfigureAwait(false);
        await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
    }
}
