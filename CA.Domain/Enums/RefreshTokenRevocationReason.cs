namespace CA.Domain.Enums;

public enum RefreshTokenRevocationReason : byte
{
    Rotated = 1,
    Reused = 2,
    UserLogout = 3,
    Compromised = 4,
    Administrative = 5
}
