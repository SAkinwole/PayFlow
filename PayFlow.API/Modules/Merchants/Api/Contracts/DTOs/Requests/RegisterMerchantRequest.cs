using System.ComponentModel.DataAnnotations;

namespace PayFlow.API.Modules.Merchants.Api.Contracts.DTOs.Requests;

public class RegisterMerchantRequest
{
    [Required]
    [MaxLength(200)]
    public required string BusinessName { get; set; }

    [MaxLength(1000)]
    public string? Description { get; set; }

    [Required]
    [EmailAddress]
    [MaxLength(320)]
    public required string OfficialEmail { get; set; }

    [Required]
    [MaxLength(20)]
    public required string OfficialPhone { get; set; }

    [Required]
    [MaxLength(500)]
    public required string BusinessAddress { get; set; }
}
