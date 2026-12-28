namespace PayFlow.Modules.Payments.Domain.Enums;

/// <summary>Environment in which the logical payment was created; owned by Payments.</summary>
public enum PaymentEnvironment
{
    Sandbox = 1,
    Production = 2
}
