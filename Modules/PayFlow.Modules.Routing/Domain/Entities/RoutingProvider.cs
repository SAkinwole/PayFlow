namespace PayFlow.Modules.Routing.Domain.Entities;

public class RoutingProvider
{
    public Guid Id { get; set; }
    public Guid RoutingProfileId { get; set; }
    public Guid ProviderId { get; set; }
    public int Priority { get; set; }
    public bool IsDefault { get; set; }
    public bool IsEnabled { get; set; }
}