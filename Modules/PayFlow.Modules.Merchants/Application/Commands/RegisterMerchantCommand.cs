namespace PayFlow.Modules.Merchants.Application.Commands;

public sealed record RegisterMerchantCommand(
    string FirstName,
    string LastName,
    string Email,
    string Password,
    string BusinessName,
    string? Description,
    string OfficialEmail,
    string OfficialPhone,
    string BusinessAddress
);
