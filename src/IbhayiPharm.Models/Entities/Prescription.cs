namespace IbhayiPharm.Models.Entities;

public class Prescription
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public int DoctorId { get; set; }
    public int PharmacistId { get; set; }
    public string PrescriptionPdfPath { get; set; } = string.Empty;
    public DateTime PrescriptionDate { get; set; }
    public PrescriptionStatus Status { get; set; } = PrescriptionStatus.Pending;
    public decimal TotalAmount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? ReadyForCollectionDate { get; set; }
    
    // Navigation properties
    public virtual Customer? Customer { get; set; }
    public virtual Doctor? Doctor { get; set; }
    public virtual Pharmacist? Pharmacist { get; set; }
    public virtual ICollection<PrescriptionMedication> Medications { get; set; } = new List<PrescriptionMedication>();
    public virtual ICollection<Dispensing> Dispensings { get; set; } = new List<Dispensing>();
}

public enum PrescriptionStatus
{
    Pending = 0,
    Submitted = 1,
    ReadyForCollection = 2,
    Collected = 3,
    Cancelled = 4
}
