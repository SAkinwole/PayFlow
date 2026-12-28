using PayFlow.Modules.Identity.Contracts;
using PayFlow.Modules.Merchants.Application.DTOs;
using PayFlow.Modules.Merchants.Application.Interfaces;
using PayFlow.Modules.Merchants.Application.Validators;
using PayFlow.Modules.Merchants.Domain.Entities;
using PayFlow.Modules.Merchants.Domain.Enums;

namespace PayFlow.Modules.Merchants.Application.Commands;

public sealed class RegisterMerchantHandler
{
    private readonly IUserAccountService _userAccountService;
    private readonly IApiCredentialGenerator _credentialGenerator;
    private readonly IMerchantRegistrationRepository _merchantRepository;
    private  readonly RegisterMerchantValidator _validator;

    public RegisterMerchantHandler(IUserAccountService userAccountService, IApiCredentialGenerator credentialGenerator, 
                                        IMerchantRegistrationRepository merchantRepository, RegisterMerchantValidator validator)
    {
        _userAccountService = userAccountService;
        _credentialGenerator = credentialGenerator;
        _merchantRepository = merchantRepository;
        _validator = validator;
    }

    public async Task<RegisterMerchantResult> HandleAsync(RegisterMerchantCommand command, CancellationToken cancellationToken = default)
    {
        // 1. Basic input validation
        var validationErrors = _validator.Validate(command);

        if (validationErrors.Count > 0)
        {
            return RegisterMerchantResult.Failure(validationErrors, "validation_error");
        }

        var email = command.Email.Trim();
        var officialEmail = command.OfficialEmail
                                .Trim()
                                .ToLowerInvariant();

        cancellationToken.ThrowIfCancellationRequested();

        // 2. Create the Identity user

        var merchantExists =  await _merchantRepository.ExistsByOfficialEmailAsync(officialEmail, cancellationToken);

        if (merchantExists)
        {
            return RegisterMerchantResult.Failure(["A merchant with this official email is already registered."], "merchant_already_exists");
        }

        var userResult = await _userAccountService.CreateUserAsync(
                            new CreateUserRequest(
                                command.FirstName.Trim(),
                                command.LastName.Trim(),
                                email,
                                command.Password),
                            cancellationToken);

        if (!userResult.Succeeded || userResult.UserId is null)
        {
            return RegisterMerchantResult.Failure(userResult.Errors, "identity_registration_failed");
        }


        // 3. Generate sandbox API credentials
        var generatedCredentials =
            _credentialGenerator.GenerateSandboxCredentials();

        // 4. Create Merchant
        var merchantId = Guid.NewGuid();

        var merchant = new Merchant
        {
            Id = merchantId,
            BusinessName = command.BusinessName.Trim(),
            Description = command.Description?.Trim(),
            OfficialEmail = officialEmail,
            OfficialPhone = command.OfficialPhone.Trim(),
            BusinessAddress = command.BusinessAddress.Trim(),
            AccountStatus = MerchantStatus.Active,
            SandboxAccessEnabled = true,
            ProductionOnboardingStatus = ProductionOnboardingStatus.NotSubmitted,
            ProductionAccessEnabled = false,
            CreatedAtUtc = DateTimeOffset.UtcNow
        };

        // 5. Create Owner membership
        var merchantUser = new MerchantUser
        {
            Id = Guid.NewGuid(),
            MerchantId = merchantId,
            UserId = userResult.UserId.Value,
            Role = MerchantUserRole.Owner,
            Status = MembershipStatus.Active,
            CreatedAtUtc = DateTimeOffset.UtcNow
        };

        // 6. Create sandbox credential record
        var merchantCredential = new MerchantCredential
        {
            Id = Guid.NewGuid(),
            MerchantId = merchantId,
            PublicKey = generatedCredentials.PublicKey,
            SecretKeyPrefix = generatedCredentials.SecretKeyPrefix,
            SecretKeyHash = generatedCredentials.SecretKeyHash,
            Environment = CredentialEnvironment.Sandbox,
            CreatedAtUtc = DateTimeOffset.UtcNow
        };

        merchant.Users.Add(merchantUser);
        merchant.Credentials.Add(merchantCredential);

        // 7. Persist the merchant aggregate
        await _merchantRepository.AddAsync(
            merchant,
            cancellationToken);

        // 8. Return the plaintext secret once
        return RegisterMerchantResult.Success(
            merchant.Id,
            userResult.UserId.Value,
            merchant.BusinessName,
            generatedCredentials.PublicKey,
            generatedCredentials.SecretKey);
    }
}
