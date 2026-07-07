namespace CA.Domain.Common;

/// <summary>
/// Represents a stable business error that can be safely returned to clients.
/// </summary>
public sealed record Error(string Code, string Description)
{
    public static readonly Error None = new(string.Empty, string.Empty);

    public static Error Validation(string code, string description) => new(code, description);

    public static Error Unauthorized(string code, string description) => new(code, description);

    public static Error Conflict(string code, string description) => new(code, description);

    public static Error Failure(string code, string description) => new(code, description);
}
