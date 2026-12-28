namespace PayFlow.Modules.Identity.Contracts;

public interface IUserAccountService
{
    Task<UserAccountResult> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken = default);
}