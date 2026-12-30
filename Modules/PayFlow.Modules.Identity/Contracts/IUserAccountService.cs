using PayFlow.Modules.Identity.Application.Commands;

namespace PayFlow.Modules.Identity.Contracts;

public interface IUserAccountService
{
    Task<UserAccountResult> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken = default);
    Task<UserTokenResult?> GetUserForTokenAsync(Guid userId, CancellationToken cancellationToken = default);
    //Task<LoginResult> LoginUserAsync(LoginUserRequest request, CancellationToken cancellationToken = default);
    //Task<UserProfileResult?> GetUserProfileAsync(Guid userId, CancellationToken cancellationToken = default);
}