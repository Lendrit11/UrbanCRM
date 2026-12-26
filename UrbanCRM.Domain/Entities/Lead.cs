using UrbanCRM.Domain.Enums;

namespace UrbanCRM.Domain.Entities;

public class Lead
{
    public Guid Id { get; set; }
    public Guid BusinessId { get; set; }
    public required string Title { get; set; }
    public LeadSource Source { get; set; }
    public LeadStage Stage { get; set; } = LeadStage.New;
    public string Notes { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public Business Business { get; set; } = null!;
}