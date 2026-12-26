using UrbanCRM.Domain.Enums;

namespace UrbanCRM.Domain.Entities;

public class StaffUser
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public StaffRole Role { get; set; }
}