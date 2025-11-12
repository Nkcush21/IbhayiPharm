namespace IbhayiPharm.Models.Entities;

public class Customer : User
{
    public string IdNumber { get; set; } = string.Empty;
    public string CellphoneNumber { get; set; } = string.Empty;
    public string? Allergies { get; set; }
    public DateTime DateOfBirth { get; set; }
    
    // Navigation properties
    public virtual ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
