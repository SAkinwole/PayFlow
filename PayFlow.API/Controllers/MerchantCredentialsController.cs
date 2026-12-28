using Microsoft.AspNetCore.Mvc;
using PayFlow.API.Contracts.Merchants;
using PayFlow.Modules.Merchants.Application.Commands;
using PayFlow.Modules.Merchants.Application.DTOs;
using PayFlow.Modules.Merchants.Application.Queries;

namespace PayFlow.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MerchantCredentialsController : ControllerBase
{
	private readonly GetMerchantCredentialsHandler _getMerchantCredentialsHandler;
    private readonly RotateMerchantCredentialHandler _rotateMerchantCredentialHandler;
    private readonly RevokeMerchantCredentialHandler _revokeMerchantCredentialHandler;  
    public MerchantCredentialsController(GetMerchantCredentialsHandler getMerchantCredentialsHandler, RotateMerchantCredentialHandler rotateMerchantCredentialHandler,
                                            RevokeMerchantCredentialHandler revokeMerchantCredentialHandler)
	{
		_getMerchantCredentialsHandler = getMerchantCredentialsHandler;
		_rotateMerchantCredentialHandler = rotateMerchantCredentialHandler;
		_revokeMerchantCredentialHandler = revokeMerchantCredentialHandler;
	}


    [HttpGet("credentials")]
    [ProducesResponseType(typeof(MerchantCredentialsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCredentials([FromQuery] Guid merchantId, CancellationToken cancellationToken)
    {
        var query = new GetMerchantCredentialsQuery(merchantId);
        var result = await _getMerchantCredentialsHandler.HandleAsync(query, cancellationToken);

        if (result.Credentials.Count == 0)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Merchant credentials not found",
                Extensions = { ["traceId"] = HttpContext.TraceIdentifier }
            });
        }

        return Ok(result);
    }


    [HttpPost("rotate")]
    [ProducesResponseType(
    typeof(RotateMerchantCredentialResult),
    StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RotateCredential([FromBody] RotateMerchantCredential request, CancellationToken cancellationToken)
    {
        var result = await _rotateMerchantCredentialHandler.HandleAsync(request, cancellationToken);

        if (result is null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Credential not found or cannot be rotated.",
                Extensions =
            {
                ["traceId"] = HttpContext.TraceIdentifier
            }
            });
        }

        return Ok(result);
    }

    [HttpDelete("credentials/{credentialId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RevokeCredential(Guid credentialId, [FromQuery] Guid merchantId, CancellationToken cancellationToken)
    {
        var command = new RevokeMerchantCredential(merchantId, credentialId);

        var result = await _revokeMerchantCredentialHandler.HandleAsync(command, cancellationToken);

        if (!result.Succeeded)
        {
            if (result.ErrorCode == "credential_not_found")
            {
                return NotFound(new ProblemDetails
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "Credential not found.",
                    Extensions =
                {
                    ["traceId"] = HttpContext.TraceIdentifier
                }
                });
            }

            return Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Credential cannot be revoked.",
                Detail = result.ErrorCode == "credential_already_revoked"
                    ? "This credential has already been revoked."
                    : "The credential revocation could not be completed.",
                Extensions =
                {
                    ["traceId"] = HttpContext.TraceIdentifier
                }
            });
        }

        return Ok(new
        {
            message = "Credential successfully revoked.",
            credentialId
        });
    }
}   
          


//Method Endpoint    Responsibility
//GET	/api/v1/merchants/credentials List credentials
//POST	/api/v1/merchants/credentials/rotate Rotate a credential
//DELETE	/api/v1/merchants/credentials/{credentialId}	Revoke a credential