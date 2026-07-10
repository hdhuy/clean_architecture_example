using CA.Application.Abstractions.Repositories;
using CA.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CA.Infrastructure.Persistence.Repositories;

public sealed class EmailVerificationTokenRepository : IEmailVerificationTokenRepository
{
    private readonly ApplicationDbContext _context;

    public EmailVerificationTokenRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<EmailVerificationToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default)
        => _context.EmailVerificationTokens
            .Include(token => token.Account)
            .SingleOrDefaultAsync(token => token.TokenHash == tokenHash, cancellationToken);

    public void Add(EmailVerificationToken token) => _context.EmailVerificationTokens.Add(token);
}
