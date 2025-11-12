namespace IbhayiPharm.Models.Entities;

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int PrescriptionId { get; set; }
    public DateTime OrderDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public virtual Order? Order { get; set; }
    public virtual Prescription? Prescription { get; set; }
}
