namespace IbhayiPharm.Models.Entities;

public class MedicationOrderItem
{
    public int Id { get; set; }
    public int MedicationOrderId { get; set; }
    public int MedicationId { get; set; }
    public int QuantityOrdered { get; set; }
    public int QuantityReceived { get; set; }
    public decimal UnitPrice { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public virtual MedicationOrder? MedicationOrder { get; set; }
    public virtual Medication? Medication { get; set; }
}
