using Microsoft.AspNetCore.Identity;
using PayFlow.Modules.Identity.Application.Interfaces;
using PayFlow.Modules.Identity.Contracts;
using PayFlow.Modules.Identity.Infrastructure.Persistence;
using PayFlow.Modules.Identity.Infrastructure.Persistence.Entities;

namespace PayFlow.Modules.Identity.Infrastructure.Services;

internal sealed class UserAccountService : IUserAccountService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ITokenGenerator _tokenGenerator;
    private readonly IdentityDbContext _identityDbContext;

    public UserAccountService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        ITokenGenerator tokenGenerator,
        IdentityDbContext identityDbContext)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _tokenGenerator = tokenGenerator;
        _identityDbContext = identityDbContext;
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

    public async Task<UserTokenResult?> GetUserForTokenAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var user = await _userManager.FindByIdAsync(userId.ToString());

        if (user is null)
            return null;

        var roles = await _userManager.GetRolesAsync(user);

        return new UserTokenResult(
            user.Id,
            user.Email!,
            user.IsActive,
            roles.ToArray());
    }
}
