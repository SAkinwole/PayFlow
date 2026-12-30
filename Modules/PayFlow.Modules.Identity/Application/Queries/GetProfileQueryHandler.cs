using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PayFlow.Modules.Identity.Application.Commands;
using PayFlow.Modules.Identity.Contracts;
using PayFlow.Modules.Identity.Infrastructure.Persistence.Entities;

namespace PayFlow.Modules.Identity.Application.Queries;

public class GetProfileQueryHandler
{
    private readonly UserManager<ApplicationUser> _userManager;
    public GetProfileQueryHandler(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<UserProfileResult?> HandleAsync(GetProfileQuery query, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var user = await _userManager.FindByIdAsync(query.UserId.ToString());

        if (user is null || !user.IsActive)
        {
            return UserProfileResult.Failure(
                "Invalid Email or Password");
        }

        return UserProfileResult.Success(
            user.Id,
            user.FirstName,
            user.LastName,
            user.Email!,
            user.EmailConfirmed);
    }

}