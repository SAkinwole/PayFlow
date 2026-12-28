
using Microsoft.AspNetCore.Identity;
using PayFlow.Modules.Identity.Contracts;
using PayFlow.Modules.Identity.Infrastructure.Persistence.Entities;

namespace PayFlow.Modules.Identity.Infrastructure.Services;

internal sealed class UserAccountService : IUserAccountService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public UserAccountService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<UserAccountResult> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Email = request.Email.Trim(),
            UserName = request.Email.Trim(),
            EmailConfirmed = false,
            IsActive = true
        };

        var result = await _userManager.CreateAsync(
            user,
            request.Password);

        if (!result.Succeeded)
        {
            var errors = result.Errors
                .Select(error => error.Description)
                .ToArray();

            return new UserAccountResult(
                false,
                null,
                errors);
        }

        return new UserAccountResult(
            true,
            user.Id,
            Array.Empty<string>());
    }
}
