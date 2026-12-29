using PayFlow.Modules.Identity.Application.DTOs;

namespace PayFlow.Modules.Identity.Application.Interfaces;

public interface ITokenGenerator
{
    TokenResponse GenerateTokens(Guid userId, string email, IReadOnlyCollection<string> roles);
}