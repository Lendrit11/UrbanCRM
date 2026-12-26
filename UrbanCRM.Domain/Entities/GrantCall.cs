using UrbanCRM.Domain.Enums;

namespace UrbanCRM.Domain.Entities;

public class GrantCall
{
    public Guid Id { get; set; }
    public required string Title { get; set; }
    public string Funder { get; set; } = string.Empty;
    public DateTime? Deadline { get; set; }
    public GrantStatus Status { get; set; }
    public string Summary { get; set; } = string.Empty;
    public bool IsSample { get; set; }
}