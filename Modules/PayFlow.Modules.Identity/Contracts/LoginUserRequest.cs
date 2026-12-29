namespace PayFlow.Modules.Identity.Contracts;

public record LoginUserRequest(
       string Email,
       string Password
);
