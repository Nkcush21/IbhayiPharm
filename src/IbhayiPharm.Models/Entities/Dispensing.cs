namespace IbhayiPharm.Models.Entities;

public class Dispensing
{
    public int Id { get; set; }
    public int PrescriptionId { get; set; }
    public int MedicationId { get; set; }
    public int PharmacistId { get; set; }
    public int QuantityDispensed { get; set; }
    public DateTime DispensingDate { get; set; }
    public DispensingStatus Status { get; set; } = DispensingStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public virtual Prescription? Prescription { get; set; }
    public virtual Medication? Medication { get; set; }
    public virtual Pharmacist? Pharmacist { get; set; }
}

public enum DispensingStatus
{
    Pending = 0,
    Dispensed = 1,
    Returned = 2,
    PartiallyDispensed = 3
}
