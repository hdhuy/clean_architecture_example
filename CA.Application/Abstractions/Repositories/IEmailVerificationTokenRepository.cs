using CA.Domain.Entities;

namespace CA.Application.Abstractions.Repositories;

public interface IEmailVerificationTokenRepository
{
    Task<EmailVerificationToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default);

    void Add(EmailVerificationToken token);
}
