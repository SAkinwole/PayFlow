namespace PayFlow.Modules.Identity.Contracts;

public sealed record UserTokenResult(
    Guid UserId,
    string Email,
    bool IsActive,
    IReadOnlyCollection<string> Roles
);