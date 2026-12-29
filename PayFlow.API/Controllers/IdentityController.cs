using Microsoft.AspNetCore.Mvc;
using PayFlow.Modules.Identity.Contracts;

namespace PayFlow.API.Controllers;

[ApiController]
[Route("api/identity")]
public sealed class IdentityController : ControllerBase
{
    private readonly IUserAccountService _userAccountService;

    public IdentityController(IUserAccountService userAccountService)
    {
        _userAccountService = userAccountService;
    }

    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginUserRequest request, CancellationToken cancellationToken)
    {
        var result = await _userAccountService.LoginUserAsync(request, cancellationToken);

        if (!result.Succeeded)
        {
            return Unauthorized(new
            {
                message = result.ErrorMessage
            });
        }

        return Ok(result);
    }
}