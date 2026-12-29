using Microsoft.AspNetCore.Identity;
using PayFlow.Modules.Identity.Application.Commands;
using PayFlow.Modules.Identity.Application.Interfaces;
using PayFlow.Modules.Identity.Contracts;
using PayFlow.Modules.Identity.Domain.Entities;
using PayFlow.Modules.Identity.Infrastructure.Persistence;
using PayFlow.Modules.Identity.Infrastructure.Persistence.Entities;
using System.Security.Cryptography;
using System.Text;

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

    public async Task<LoginResult> LoginUserAsync(LoginUserRequest request,  CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            return LoginResult.Failure("Invalid email or password.");
        }

        var user = await _userManager.FindByEmailAsync(request.Email.Trim());

        if (user is null || !user.IsActive)
        {
            return LoginResult.Failure("Invalid email or password.");
        }

        // Verify password and apply Identity lockout policy.
        var signInResult = await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);

        if (!signInResult.Succeeded)
        {
            return LoginResult.Failure(
                "Invalid email or password.");
        }

        // Retrieve the user's system-level Identity roles.
        var roles = await _userManager.GetRolesAsync(user);

        var tokens = _tokenGenerator.GenerateTokens(user.Id, user.Email!, roles.ToList());

        // Store only the hash of the refresh token.
        var refreshTokenHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(tokens.RefreshToken)));

        var refreshToken = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = refreshTokenHash,
            CreatedAtUtc = DateTimeOffset.UtcNow,
            ExpiresAtUtc = tokens.RefreshTokenExpiresAtUtc
        };

        await _identityDbContext.RefreshTokens.AddAsync(
            refreshToken,
            cancellationToken);

        await _identityDbContext.SaveChangesAsync(
            cancellationToken);

        return LoginResult.Success(
            tokens.AccessToken,
            tokens.AccessTokenExpiresAtUtc,
            tokens.RefreshToken,
            tokens.RefreshTokenExpiresAtUtc);
    }
}
