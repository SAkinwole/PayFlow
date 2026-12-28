namespace PayFlow.Modules.Routing.Domain.Entities;

public class RoutingRuleCondition
{
    public Guid Id { get; set; }
    public Guid RoutingRuleId { get; set; }
    public string Field { get; set; } = string.Empty;
    public string Operator { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}