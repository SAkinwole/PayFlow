namespace PayFlow.Modules.Identity.Contracts;

public sealed record CreateUserRequest(
    string FirstName,
    string LastName,
    string Email,
    string Password
);