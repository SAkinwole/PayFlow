using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PayFlow.API.Data;
using PayFlow.API.Modules.Merchants.Api.Contracts.DTOs.Requests;
using PayFlow.API.Modules.Merchants.Domain.Entities;
using PayFlow.API.Modules.Merchants.Domain.Enums;

namespace PayFlow.API.Modules.Merchants.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class MerchantsController : ControllerBase
    {
        private readonly PayFlowDbContext _context;
        public MerchantsController(PayFlowDbContext context)
        {
            _context = context;
        }

        [HttpPost("register")]
        public async Task<IActionResult> CreateMerchant([FromBody] RegisterMerchantRequest merchant)
        {
            var email = merchant.OfficialEmail.Trim().ToLower();

            var emailExists = await _context.Merchants
                .AnyAsync(m => m.OfficialEmail == email);

            if (emailExists)
            {
                return BadRequest("Merchant with this email already exists.");
            }

            var newMerchant = new Merchant
            {
                Id = Guid.NewGuid(),
                BusinessName = merchant.BusinessName,
                Description = merchant.Description,
                OfficialEmail = email,
                OfficialPhone = merchant.OfficialPhone,
                BusinessAddress = merchant.BusinessAddress
            };

            newMerchant.SandboxAccessEnabled = true;
            newMerchant.ProductionAccessEnabled = false;
            newMerchant.ProductionOnboardingStatus = ProductionOnboardingStatus.NotSubmitted;
            newMerchant.AccountStatus = MerchantStatus.Active;

            _context.Merchants.Add(newMerchant);
            await _context.SaveChangesAsync();

            return StatusCode(StatusCodes.Status201Created, new
            {
                message = "Merchant registered successfully.",
                merchantId = newMerchant.Id
            });
        }
    }
}

//1.Check whether the official email is already registered.
//2. Map the request DTO to a Merchant entity.
//3. Set the initial merchant lifecycle values.
//4. Save the merchant to SQL Server.
//5. Return an appropriate response.