using CA.Application.Abstractions.Repositories;
using CA.Domain.Entities;
using CA.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace CA.Infrastructure.Persistence.Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;

    public UserRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<User?> GetByEmailAsync(Email email, CancellationToken cancellationToken = default)
        => WithRoles()
            .SingleOrDefaultAsync(user => user.Email.NormalizedValue == email.NormalizedValue, cancellationToken);

    public Task<User?> GetByRefreshTokenHashAsync(string refreshTokenHash, CancellationToken cancellationToken = default)
        => WithRolesAndRefreshTokens()
            .SingleOrDefaultAsync(
                user => user.RefreshTokens.Any(refreshToken => refreshToken.TokenHash == refreshTokenHash),
                cancellationToken);

    public Task<User?> GetByIdAsync(UserId userId, CancellationToken cancellationToken = default)
        => WithRoles().SingleOrDefaultAsync(user => user.Id == userId, cancellationToken);

    public void Add(User user) => _context.Users.Add(user);

    private IQueryable<User> WithRoles()
        => _context.Users
            .Include(user => user.UserRoles)
            .ThenInclude(userRole => userRole.Role);

    private IQueryable<User> WithRolesAndRefreshTokens()
        => WithRoles()
            .Include(user => user.RefreshTokens);
}
