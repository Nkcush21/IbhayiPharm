using Microsoft.EntityFrameworkCore;
using IbhayiPharm.Models.Entities;

namespace IbhayiPharm.Data;

public class PharmacyDbContext : DbContext
{
    public PharmacyDbContext(DbContextOptions<PharmacyDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Pharmacist> Pharmacists { get; set; }
    public DbSet<PharmacyManager> PharmacyManagers { get; set; }
    public DbSet<Pharmacy> Pharmacies { get; set; }
    public DbSet<ActiveIngredient> ActiveIngredients { get; set; }
    public DbSet<DosageForm> DosageForms { get; set; }
    public DbSet<MedicationSupplier> MedicationSuppliers { get; set; }
    public DbSet<Medication> Medications { get; set; }
    public DbSet<MedicationIngredient> MedicationIngredients { get; set; }
    public DbSet<Doctor> Doctors { get; set; }
    public DbSet<Prescription> Prescriptions { get; set; }
    public DbSet<PrescriptionMedication> PrescriptionMedications { get; set; }
    public DbSet<Dispensing> Dispensings { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<MedicationOrder> MedicationOrders { get; set; }
    public DbSet<MedicationOrderItem> MedicationOrderItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User TPH Configuration
        modelBuilder.Entity<User>()
            .HasDiscriminator<string>("user_type")
            .HasValue<Customer>("Customer")
            .HasValue<Pharmacist>("Pharmacist")
            .HasValue<PharmacyManager>("Manager");

        // User table
        modelBuilder.Entity<User>()
            .HasKey(u => u.Id);
        
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // Pharmacy Configuration
        modelBuilder.Entity<Pharmacy>()
            .HasOne(p => p.ResponsiblePharmacist)
            .WithMany()
            .HasForeignKey(p => p.ResponsiblePharmacistId)
            .OnDelete(DeleteBehavior.SetNull);

        // Medication Configuration
        modelBuilder.Entity<Medication>()
            .HasOne(m => m.DosageForm)
            .WithMany(df => df.Medications)
            .HasForeignKey(m => m.DosageFormId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Medication>()
            .HasOne(m => m.Supplier)
            .WithMany(s => s.Medications)
            .HasForeignKey(m => m.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Medication>()
            .HasIndex(m => m.Name)
            .IsUnique();

        // MedicationIngredient Configuration
        modelBuilder.Entity<MedicationIngredient>()
            .HasOne(mi => mi.Medication)
            .WithMany(m => m.MedicationIngredients)
            .HasForeignKey(mi => mi.MedicationId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<MedicationIngredient>()
            .HasOne(mi => mi.ActiveIngredient)
            .WithMany(ai => ai.MedicationIngredients)
            .HasForeignKey(mi => mi.ActiveIngredientId)
            .OnDelete(DeleteBehavior.Cascade);

        // Prescription Configuration
        modelBuilder.Entity<Prescription>()
            .HasOne(p => p.Customer)
            .WithMany(c => c.Prescriptions)
            .HasForeignKey(p => p.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Prescription>()
            .HasOne(p => p.Doctor)
            .WithMany(d => d.Prescriptions)
            .HasForeignKey(p => p.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Prescription>()
            .HasOne(p => p.Pharmacist)
            .WithMany(ph => ph.PrescriptionsLoaded)
            .HasForeignKey(p => p.PharmacistId)
            .OnDelete(DeleteBehavior.Restrict);

        // PrescriptionMedication Configuration
        modelBuilder.Entity<PrescriptionMedication>()
            .HasOne(pm => pm.Prescription)
            .WithMany(p => p.Medications)
            .HasForeignKey(pm => pm.PrescriptionId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PrescriptionMedication>()
            .HasOne(pm => pm.Medication)
            .WithMany(m => m.PrescriptionMedications)
            .HasForeignKey(pm => pm.MedicationId)
            .OnDelete(DeleteBehavior.Restrict);

        // Dispensing Configuration
        modelBuilder.Entity<Dispensing>()
            .HasOne(d => d.Prescription)
            .WithMany(p => p.Dispensings)
            .HasForeignKey(d => d.PrescriptionId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Dispensing>()
            .HasOne(d => d.Medication)
            .WithMany(m => m.Dispensings)
            .HasForeignKey(d => d.MedicationId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Dispensing>()
            .HasOne(d => d.Pharmacist)
            .WithMany(p => p.Dispensings)
            .HasForeignKey(d => d.PharmacistId)
            .OnDelete(DeleteBehavior.Restrict);

        // Order Configuration
        modelBuilder.Entity<Order>()
            .HasOne(o => o.Customer)
            .WithMany(c => c.Orders)
            .HasForeignKey(o => o.CustomerId)
            .OnDelete(DeleteBehavior.Cascade);

        // OrderItem Configuration
        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Order)
            .WithMany(o => o.Items)
            .HasForeignKey(oi => oi.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Prescription)
            .WithMany()
            .HasForeignKey(oi => oi.PrescriptionId)
            .OnDelete(DeleteBehavior.Restrict);

        // MedicationOrder Configuration
        modelBuilder.Entity<MedicationOrder>()
            .HasOne(mo => mo.Supplier)
            .WithMany(s => s.MedicationOrders)
            .HasForeignKey(mo => mo.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        // MedicationOrderItem Configuration
        modelBuilder.Entity<MedicationOrderItem>()
            .HasOne(moi => moi.MedicationOrder)
            .WithMany(mo => mo.Items)
            .HasForeignKey(moi => moi.MedicationOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<MedicationOrderItem>()
            .HasOne(moi => moi.Medication)
            .WithMany(m => m.MedicationOrders)
            .HasForeignKey(moi => moi.MedicationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
