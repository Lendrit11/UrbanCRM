using System.Diagnostics;

namespace UrbanCRM.Domain.Entities;

public class Business
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public string Category { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public ICollection<Contact> Contacts { get; set; } = new List<Contact>();
    public ICollection<Lead> Leads { get; set; } = new List<Lead>();
    public ICollection<Communication> Communications { get; set; } = new List<Communication>();
    public ICollection<Activity> Activities { get; set; } = new List<Activity>();
}