namespace PayFlow.Modules.Identity.Application.Commands;

public sealed record LogoutResult(bool Succeeded)
{
    public static LogoutResult Success() => new(true);
}