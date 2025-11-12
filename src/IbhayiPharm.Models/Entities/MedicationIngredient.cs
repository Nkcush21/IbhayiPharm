namespace IbhayiPharm.Models.Entities;

public class MedicationIngredient
{
    public int Id { get; set; }
    public int MedicationId { get; set; }
    public int ActiveIngredientId { get; set; }
    public string Strength { get; set; } = string.Empty; // e.g., "500mg"
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public virtual Medication? Medication { get; set; }
    public virtual ActiveIngredient? ActiveIngredient { get; set; }
}
