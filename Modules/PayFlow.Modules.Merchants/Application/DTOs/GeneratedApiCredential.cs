namespace PayFlow.Modules.Merchants.Application.DTOs;

public sealed class GeneratedApiCredential
{
    public required string PublicKey { get; init; }

    // Plaintext secret. Return to merchant once; never persist.
    public required string SecretKey { get; init; }

    // Safe to persist and use for credential lookup.
    public required string SecretKeyPrefix { get; init; }

    // Persist this instead of SecretKey.
    public required string SecretKeyHash { get; init; }
}