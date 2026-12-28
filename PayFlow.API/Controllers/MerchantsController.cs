using Microsoft.AspNetCore.Mvc;
using PayFlow.API.Contracts.Merchants;
using PayFlow.Modules.Merchants.Application.Commands;

namespace PayFlow.API.Controllers;

[ApiController]
[Route("api/v1/merchants")]
public sealed class MerchantsController : ControllerBase
{
    private readonly RegisterMerchantHandler _registerMerchantHandler;

    public MerchantsController(RegisterMerchantHandler registerMerchantHandler)
    {
        _registerMerchantHandler = registerMerchantHandler;
    }

    [HttpPost("register")]
    [ProducesResponseType(typeof(RegisterMerchantResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] RegisterMerchantRequest request, CancellationToken cancellationToken)
    {
        var command = new RegisterMerchantCommand(
            request.FirstName,
            request.LastName,
            request.Email,
            request.Password,
            request.BusinessName,
            request.Description,
            request.OfficialEmail,
            request.OfficialPhone,
            request.BusinessAddress);

        var result = await _registerMerchantHandler.HandleAsync(command, cancellationToken);

        if (!result.Succeeded)
        {
            if (result.ErrorCode == "merchant_already_exists")
            {
                return Conflict(new ProblemDetails
                {
                    Status = StatusCodes.Status409Conflict,
                    Title = "Merchant already exists",
                    Detail = result.Errors.FirstOrDefault(),
                    Extensions = { ["traceId"] = HttpContext.TraceIdentifier }
                });
            }

            return BadRequest(new ValidationProblemDetails(
                    new Dictionary<string, string[]>
                    {
                        ["registration"] = result.Errors.ToArray()
                    })
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Registration validation failed.",
                Extensions = { ["traceId"] = HttpContext.TraceIdentifier }
            });
        }

        var response = new RegisterMerchantResponse(
            result.MerchantId!.Value,
            result.UserId!.Value,
            result.BusinessName!,
            result.PublicKey!,
            result.SecretKey!);

        return StatusCode(StatusCodes.Status201Created, response);
    }
}