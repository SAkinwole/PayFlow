using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PayFlow.Modules.Identity.Application.Commands;
using PayFlow.Modules.Identity.Application.Queries;
using PayFlow.Modules.Identity.Contracts;
using System.Security.Claims;

namespace PayFlow.API.Controllers;

[ApiController]
[Route("api/v1/identity")]
public sealed class IdentityController : ControllerBase
{
    private readonly LoginCommandHandler _loginCommandHandler;
    private readonly GetProfileQueryHandler _getProfileQueryHandler;
    private readonly RefreshTokenCommandHandler _refreshTokenCommandHandler;
    private readonly LogoutCommandHandler _logoutCommandHandler;
    private readonly LogoutAllCommandHandler _logoutAllCommandHandler;

    public IdentityController(LoginCommandHandler loginCommandHandler, GetProfileQueryHandler getProfileQueryHandler, 
                                    RefreshTokenCommandHandler refreshTokenCommandHandler, LogoutCommandHandler logoutCommandHandler,
                                    LogoutAllCommandHandler logoutAllCommandHandler)
    {
        _loginCommandHandler = loginCommandHandler;
        _getProfileQueryHandler = getProfileQueryHandler;
        _refreshTokenCommandHandler = refreshTokenCommandHandler;
        _logoutCommandHandler = logoutCommandHandler;
        _logoutAllCommandHandler = logoutAllCommandHandler;
    }

    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginUserRequest request, CancellationToken cancellationToken)
    {
        var command = new LoginCommand(request.Email, request.Password);
        var result = await _loginCommandHandler.HandleAsync(command, cancellationToken);

        if (!result.Succeeded)
        {
            return Unauthorized(new
            {
                message = result.ErrorMessage
            });
        }

        return Ok(result);
    }


    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUser(CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");

        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized();
        }

        var query = new GetProfileQuery(userId);
        var result = await _getProfileQueryHandler.HandleAsync(query, cancellationToken);

        return Ok(result);
    }


    [AllowAnonymous]
    [HttpPost("refresh-token")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> RefreshToken(RefreshTokenCommand command, CancellationToken cancellationToken)
    {
        var result = await _refreshTokenCommandHandler.HandleAsync(command, cancellationToken);
        if (!result.Succeeded)
        {
            return Unauthorized(new
            {
                message = result.ErrorMessage
            });
        }

        return Ok(result);
    }

    [HttpPost("logout")]
    [AllowAnonymous]
    public async Task<IActionResult> Logout([FromBody] LogoutCommand command, CancellationToken cancellationToken)
    {
        var result = await _logoutCommandHandler.Handle(command, cancellationToken);

        return Ok(result);
    }

    [HttpPost("logout-all")]
    [Authorize]
    public async Task<IActionResult> LogoutAll(CancellationToken cancellationToken)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdValue, out var userId))
            return Unauthorized();

        var command = new LogoutAllCommand(userId);

        var result = await _logoutAllCommandHandler.Handle(
            command,
            cancellationToken);

        return Ok(result);
    }
}