namespace PayFlow.Modules.Identity.Contracts;

public sealed class UserProfileResult
{
    public bool Succeeded { get; set; }
    public Guid UserId { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public bool EmailConfirmed { get; set; }
    public string? ErrorMessage { get; init; }

    public static UserProfileResult Success(
        Guid userId,
        string firstName,
        string lastName,
        string email,
        bool emailConfirmed)
    {
        return new UserProfileResult
        {
            Succeeded = true,
            UserId = userId,
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            EmailConfirmed = emailConfirmed
        };
    }

    public static UserProfileResult Failure(
        string? errorMessage)
    {
        return new UserProfileResult
        {
            Succeeded = false,
            ErrorMessage = errorMessage
        };
    }
}