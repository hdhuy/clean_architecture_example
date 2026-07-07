using CA.Domain.Entities;

namespace CA.Application.Abstractions.Authentication;

public interface IJwtService
{
    TokenPair GenerateAccessToken(User user);
}
