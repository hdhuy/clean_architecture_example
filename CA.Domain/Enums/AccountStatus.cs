namespace CA.Domain.Enums;

public enum AccountStatus : byte
{
    PendingVerification = 0,
    Active = 1,
    Suspended = 2,
    Disabled = 3
}
