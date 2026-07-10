using CA.Application.Abstractions.Repositories;
using CA.Domain.Entities;
using CA.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace CA.Infrastructure.Persistence.Repositories;

public sealed class AccountRepository : IAccountRepository
{
    private readonly ApplicationDbContext _context;

    public AccountRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<Account?> GetByEmailAsync(Email email, CancellationToken cancellationToken = default)
        => WithRoles()
            .SingleOrDefaultAsync(account => account.Email.NormalizedValue == email.NormalizedValue, cancellationToken);

    public Task<Account?> GetByRefreshTokenHashAsync(string refreshTokenHash, CancellationToken cancellationToken = default)
        => WithRolesAndRefreshTokens()
            .SingleOrDefaultAsync(
                account => account.RefreshTokens.Any(refreshToken => refreshToken.TokenHash == refreshTokenHash),
                cancellationToken);

    public Task<Account?> GetByIdAsync(AccountId accountId, CancellationToken cancellationToken = default)
        => WithRoles().SingleOrDefaultAsync(account => account.Id == accountId, cancellationToken);

    public void Add(Account account) => _context.Accounts.Add(account);

    private IQueryable<Account> WithRoles()
        => _context.Accounts
            .Include(account => account.AccountRoles)
            .ThenInclude(accountRole => accountRole.Role);

    private IQueryable<Account> WithRolesAndRefreshTokens()
        => WithRoles()
            .Include(account => account.RefreshTokens);
}
