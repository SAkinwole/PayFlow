using PayFlow.Modules.Merchants.Application.DTOs;

namespace PayFlow.Modules.Merchants.Application.Interfaces;

public interface IApiCredentialGenerator
{
    GeneratedApiCredential GenerateSandboxCredentials();
}