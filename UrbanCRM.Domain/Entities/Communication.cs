using UrbanCRM.Domain.Enums;

namespace UrbanCRM.Domain.Entities;

public class Communication
{
    public Guid Id { get; set; }
    public Guid BusinessId { get; set; }
    public CommunicationChannel Channel { get; set; }
    public DateTime OccurredAt { get; set; }
    public required string Description { get; set; }
    public Guid CreatedByStaffId { get; set; }
    public DateTime CreatedAt { get; set; }

    public Business Business { get; set; } = null!;
    public StaffUser CreatedBy { get; set; } = null!;
}