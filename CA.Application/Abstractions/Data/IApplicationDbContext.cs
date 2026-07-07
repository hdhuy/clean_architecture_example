using CA.Domain.Entities;

namespace CA.Application.Abstractions.Data;

public interface IApplicationDbContext
{
    IQueryable<User> Users { get; }

    IQueryable<Role> Roles { get; }
}
