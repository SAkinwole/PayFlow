namespace PayFlow.Modules.Identity.Application.Commands;

public record LoginCommand(
    string Email,
    string Password
);
