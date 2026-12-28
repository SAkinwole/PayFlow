using System.ComponentModel.DataAnnotations;

namespace PayFlow.API.Contracts.Merchants;

public sealed class RegisterMerchantRequest
{
    [Required]
    [MaxLength(100)]
    public string FirstName { get; init; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string LastName { get; init; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(256)]
    public string Email { get; init; } = string.Empty;

    [Required]
    [MinLength(8)]
    public string Password { get; init; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string BusinessName { get; init; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; init; }

    [Required]
    [EmailAddress]
    [MaxLength(256)]
    public string OfficialEmail { get; init; } = string.Empty;

    [Required]
    [MaxLength(30)]
    public string OfficialPhone { get; init; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string BusinessAddress { get; init; } = string.Empty;
}