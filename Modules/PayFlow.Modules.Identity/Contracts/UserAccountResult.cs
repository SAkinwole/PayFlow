namespace PayFlow.Modules.Identity.Contracts;

public sealed record UserAccountResult(
    bool Succeeded,
    Guid? UserId,
    IReadOnlyCollection<string> Errors
);