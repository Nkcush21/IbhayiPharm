namespace IbhayiPharm.Models.Entities;

public class MedicationOrder
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public int SupplierId { get; set; }
    public DateTime OrderDate { get; set; }
    public MedicationOrderStatus Status { get; set; } = MedicationOrderStatus.Pending;
    public DateTime? ReceivedDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    
    // Navigation properties
    public virtual MedicationSupplier? Supplier { get; set; }
    public virtual ICollection<MedicationOrderItem> Items { get; set; } = new List<MedicationOrderItem>();
}

public enum MedicationOrderStatus
{
    Pending = 0,
    Ordered = 1,
    PartiallyReceived = 2,
    Received = 3,
    Cancelled = 4
}
