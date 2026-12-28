using System.Security.Cryptography;
using System.Text;
using PayFlow.Modules.Merchants.Application.DTOs;
using PayFlow.Modules.Merchants.Application.Interfaces;

namespace PayFlow.Modules.Merchants.Infrastructure.Services;

internal sealed class ApiCredentialGenerator : IApiCredentialGenerator
{
    private const int KeySizeInBytes = 32;
    private const string PublicKeyPrefix = "pk_test_";
    private const string SecretKeyPrefix = "sk_test_";

    public GeneratedApiCredential GenerateSandboxCredentials()
    {
        var publicKey = GenerateKey(PublicKeyPrefix);
        var secretKey = GenerateKey(SecretKeyPrefix);

        var secretHash = SHA256.HashData(
            Encoding.UTF8.GetBytes(secretKey));

        var secretHashHex = Convert.ToHexString(secretHash);

        return new GeneratedApiCredential
        {
            PublicKey = publicKey,
            SecretKey = secretKey,
            SecretKeyPrefix = secretKey[..(SecretKeyPrefix.Length + 12)],
            SecretKeyHash = secretHashHex
        };
    }

    private static string GenerateKey(string prefix)
    {
        var randomBytes = RandomNumberGenerator.GetBytes(KeySizeInBytes);

        var randomValue = Convert.ToBase64String(randomBytes)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');

        return prefix + randomValue;
    }
}