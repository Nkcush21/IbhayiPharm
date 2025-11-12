namespace IbhayiPharm.Models.Entities;

public class Pharmacy
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string HealthCouncilRegistrationNumber { get; set; } = string.Empty;
    public string PhysicalAddress { get; set; } = string.Empty;
    public string ContactNumber { get; set; } = string.Empty;
    public string EmailAddress { get; set; } = string.Empty;
    public string? WebsiteUrl { get; set; }
    public int? ResponsiblePharmacistId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    
    // Navigation property
    public virtual Pharmacist? ResponsiblePharmacist { get; set; }
}
