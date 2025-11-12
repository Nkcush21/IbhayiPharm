namespace IbhayiPharm.Models.Entities;

public class PrescriptionMedication
{
    public int Id { get; set; }
    public int PrescriptionId { get; set; }
    public int MedicationId { get; set; }
    public int Quantity { get; set; }
    public string Instructions { get; set; } = string.Empty;
    public int NumberOfRepeats { get; set; }
    public int RemainingRepeats { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public virtual Prescription? Prescription { get; set; }
    public virtual Medication? Medication { get; set; }
}
