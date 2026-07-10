using CA.Domain.Entities;
using CA.Domain.ValueObjects;

namespace CA.Application.Abstractions.Repositories;

public interface IAccountRepository
{
    Task<Account?> GetByEmailAsync(Email email, CancellationToken cancellationToken = default);

    Task<Account?> GetByRefreshTokenHashAsync(string refreshTokenHash, CancellationToken cancellationToken = default);

    Task<Account?> GetByIdAsync(AccountId accountId, CancellationToken cancellationToken = default);

    void Add(Account account);
}
