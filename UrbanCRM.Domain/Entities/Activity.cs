using UrbanCRM.Domain.Enums;

namespace UrbanCRM.Domain.Entities;

public class Activity
{
    public Guid Id { get; set; }
    public Guid BusinessId { get; set; }
    public required string Title { get; set; }
    public DateTime? DueDate { get; set; }
    public ActivityStatus Status { get; set; } = ActivityStatus.Open;
    public string Notes { get; set; } = string.Empty;
    public Guid? AssignedToStaffId { get; set; }

    public Business Business { get; set; } = null!;
    public StaffUser? AssignedTo { get; set; }
}