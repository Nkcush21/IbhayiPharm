namespace IbhayiPharm.Models.Entities;

public class MedicationSupplier
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ContactPersonName { get; set; } = string.Empty;
    public string ContactPersonEmail { get; set; } = string.Empty;
    public string ContactPersonPhone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    
    // Navigation properties
    public virtual ICollection<Medication> Medications { get; set; } = new List<Medication>();
    public virtual ICollection<MedicationOrder> MedicationOrders { get; set; } = new List<MedicationOrder>();
}
