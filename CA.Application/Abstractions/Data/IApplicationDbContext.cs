using CA.Domain.Entities;

namespace CA.Application.Abstractions.Data;

public interface IApplicationDbContext
{
    IQueryable<Account> Accounts { get; }

    IQueryable<Role> Roles { get; }
}
