using Microsoft.AspNetCore.Identity;
using PayFlow.Modules.Identity.Application.Interfaces;
using PayFlow.Modules.Identity.Contracts;
using PayFlow.Modules.Identity.Domain.Entities;
using PayFlow.Modules.Identity.Infrastructure.Persistence;
using PayFlow.Modules.Identity.Infrastructure.Persistence.Entities;
using System.Security.Cryptography;
using System.Text;

namespace PayFlow.Modules.Identity.Application.Commands;

public class LoginCommandHandler
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ITokenGenerator _tokenGenerator;
    private readonly IdentityDbContext _identityDbContext;
    public LoginCommandHandler(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, ITokenGenerator tokenGenerator, IdentityDbContext identityDbContext)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _tokenGenerator = tokenGenerator;
        _identityDbContext = identityDbContext;
    }
    public async Task<LoginResult> HandleAsync(LoginCommand command, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (string.IsNullOrWhiteSpace(command.Email) ||
            string.IsNullOrWhiteSpace(command.Password))
        {
            return LoginResult.Failure("Invalid email or password.");
        }

        var user = await _userManager.FindByEmailAsync(command.Email.Trim());

        if (user is null || !user.IsActive)
        {
            return LoginResult.Failure("Invalid email or password.");
        }

        var signInResult = await _signInManager.CheckPasswordSignInAsync(user, command.Password, lockoutOnFailure: true);

        if (!signInResult.Succeeded)
        {
            return LoginResult.Failure(
                "Invalid email or password.");
        }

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
