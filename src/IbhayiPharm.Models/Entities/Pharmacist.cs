namespace IbhayiPharm.Models.Entities;

public class Pharmacist : User
{
    public string IdNumber { get; set; } = string.Empty;
    public string CellphoneNumber { get; set; } = string.Empty;
    public string HealthCouncilRegistrationNumber { get; set; } = string.Empty;
    public bool FirstTimeLogin { get; set; } = true;
    
    // Navigation properties
    public virtual ICollection<Prescription> PrescriptionsLoaded { get; set; } = new List<Prescription>();
    public virtual ICollection<Dispensing> Dispensings { get; set; } = new List<Dispensing>();
}
