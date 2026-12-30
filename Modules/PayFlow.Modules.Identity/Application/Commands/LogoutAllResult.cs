namespace PayFlow.Modules.Identity.Application.Commands;

public sealed class LogoutAllResult
{
    public bool Succeeded { get; set; }
    public string? Message { get; set; }
}
