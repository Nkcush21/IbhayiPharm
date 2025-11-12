namespace IbhayiPharm.Models.Entities;

public class Medication
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Schedule { get; set; } // 0 to 6
    public int DosageFormId { get; set; }
    public int SupplierId { get; set; }
    public decimal CurrentSalesPrice { get; set; }
    public int ReorderLevel { get; set; }
    public int QuantityOnHand { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    
    // Navigation properties
    public virtual DosageForm? DosageForm { get; set; }
    public virtual MedicationSupplier? Supplier { get; set; }
    public virtual ICollection<MedicationIngredient> MedicationIngredients { get; set; } = new List<MedicationIngredient>();
    public virtual ICollection<PrescriptionMedication> PrescriptionMedications { get; set; } = new List<PrescriptionMedication>();
    public virtual ICollection<Dispensing> Dispensings { get; set; } = new List<Dispensing>();
    public virtual ICollection<MedicationOrder> MedicationOrders { get; set; } = new List<MedicationOrder>();
}
