namespace UrbanCRM.Domain.Entities;

public class Contact
{
    public Guid Id { get; set; }
    public Guid BusinessId { get; set; }
    public required string FullName { get; set; }
    public string JobTitle { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;

    public Business Business { get; set; } = null!;
}