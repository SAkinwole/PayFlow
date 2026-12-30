namespace PayFlow.Modules.Identity.Application.Commands;

public record LogoutCommand(
    string RefreshToken);
