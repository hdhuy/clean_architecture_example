namespace CA.Application.Abstractions.Authentication;

public sealed record AccountAuthorizationData(
    IReadOnlyCollection<string> RoleNames,
    IReadOnlyCollection<string> PermissionCodes);
