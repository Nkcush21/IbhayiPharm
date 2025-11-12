using IbhayiPharm.Data;
using IbhayiPharm.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace IbhayiPharm.Business.Services;

public interface IPharmacyManagerService
{
    // Pharmacy Management
    Task<Pharmacy?> GetPharmacyDetailsAsync();
    Task<bool> UpdatePharmacyDetailsAsync(Pharmacy pharmacy);

    // Active Ingredient Management
    Task<List<ActiveIngredient>> GetAllActiveIngredientsAsync();
    Task<ActiveIngredient?> GetActiveIngredientByIdAsync(int id);
    Task<ActiveIngredient> CreateActiveIngredientAsync(ActiveIngredient ingredient);
    Task<bool> UpdateActiveIngredientAsync(ActiveIngredient ingredient);
    Task<bool> DeleteActiveIngredientAsync(int id);

    // Dosage Form Management
    Task<List<DosageForm>> GetAllDosageFormsAsync();
    Task<DosageForm?> GetDosageFormByIdAsync(int id);
    Task<DosageForm> CreateDosageFormAsync(DosageForm form);
    Task<bool> UpdateDosageFormAsync(DosageForm form);
    Task<bool> DeleteDosageFormAsync(int id);

    // Medication Supplier Management
    Task<List<MedicationSupplier>> GetAllSuppliersAsync();
    Task<MedicationSupplier?> GetSupplierByIdAsync(int id);
    Task<MedicationSupplier> CreateSupplierAsync(MedicationSupplier supplier);
    Task<bool> UpdateSupplierAsync(MedicationSupplier supplier);
    Task<bool> DeleteSupplierAsync(int id);

    // Medication Management
    Task<List<Medication>> GetAllMedicationsAsync();
    Task<Medication?> GetMedicationByIdAsync(int id);
    Task<Medication> CreateMedicationAsync(Medication medication);
    Task<bool> UpdateMedicationAsync(Medication medication);
    Task<bool> DeleteMedicationAsync(int id);
    Task<List<Medication>> GetMedicationsNearReorderLevelAsync();

    // Doctor Management
    Task<List<Doctor>> GetAllDoctorsAsync();
    Task<Doctor?> GetDoctorByIdAsync(int id);
    Task<Doctor> CreateDoctorAsync(Doctor doctor);
    Task<bool> UpdateDoctorAsync(Doctor doctor);
    Task<bool> DeleteDoctorAsync(int id);

    // Pharmacist User Management
    Task<List<Pharmacist>> GetAllPharmacistsAsync();
    Task<Pharmacist?> GetPharmacistByIdAsync(int id);
    Task<Pharmacist> CreatePharmacistAsync(Pharmacist pharmacist, string temporaryPassword);
    Task<bool> UpdatePharmacistAsync(Pharmacist pharmacist);
    Task<bool> DeletePharmacistAsync(int id);

    // Stock Management
    Task<bool> UpdateMedicationStockAsync(int medicationId, int newQuantity);
    Task<bool> IncrementMedicationStockAsync(int medicationId, int quantityToAdd);
    Task<List<Medication>> GetLowStockMedicationsAsync();

    // Medication Orders
    Task<List<MedicationOrder>> GetAllMedicationOrdersAsync();
    Task<MedicationOrder?> GetMedicationOrderByIdAsync(int id);
    Task<MedicationOrder> CreateMedicationOrderAsync(int supplierId, List<(int medicationId, int quantity)> items);
    Task<bool> MarkMedicationOrderAsReceivedAsync(int orderId);
}

public class PharmacyManagerService : IPharmacyManagerService
{
    private readonly PharmacyDbContext _context;
    private readonly IEmailService _emailService;
    private readonly IPasswordHasher _passwordHasher;

    public PharmacyManagerService(
        PharmacyDbContext context,
        IEmailService emailService,
        IPasswordHasher passwordHasher)
    {
        _context = context;
        _emailService = emailService;
        _passwordHasher = passwordHasher;
    }

    // Pharmacy Management
    public async Task<Pharmacy?> GetPharmacyDetailsAsync()
    {
        return await _context.Pharmacies
            .Include(p => p.ResponsiblePharmacist)
            .FirstOrDefaultAsync();
    }

    public async Task<bool> UpdatePharmacyDetailsAsync(Pharmacy pharmacy)
    {
        try
        {
            pharmacy.UpdatedAt = DateTime.UtcNow;
            _context.Pharmacies.Update(pharmacy);
            await _context.SaveChangesAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    // Active Ingredient Management
    public async Task<List<ActiveIngredient>> GetAllActiveIngredientsAsync()
    {
        return await _context.ActiveIngredients.ToListAsync();
    }

    public async Task<ActiveIngredient?> GetActiveIngredientByIdAsync(int id)
    {
        return await _context.ActiveIngredients.FindAsync(id);
    }

    public async Task<ActiveIngredient> CreateActiveIngredientAsync(ActiveIngredient ingredient)
    {
        _context.ActiveIngredients.Add(ingredient);
        await _context.SaveChangesAsync();
        return ingredient;
    }

    public async Task<bool> UpdateActiveIngredientAsync(ActiveIngredient ingredient)
    {
        try
        {
            _context.ActiveIngredients.Update(ingredient);
            await _context.SaveChangesAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> DeleteActiveIngredientAsync(int id)
    {
        try
        {
            var ingredient = await _context.ActiveIngredients.FindAsync(id);
            if (ingredient == null) return false;

            _context.ActiveIngredients.Remove(ingredient);
            await _context.SaveChangesAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    // Dosage Form Management
    public async Task<List<DosageForm>> GetAllDosageFormsAsync()
    {
        return await _context.DosageForms.ToListAsync();
    }

    public async Task<DosageForm?> GetDosageFormByIdAsync(int id)
    {
        return await _context.DosageForms.FindAsync(id);
    }

    public async Task<DosageForm> CreateDosageFormAsync(DosageForm form)
    {
        _context.DosageForms.Add(form);
        await _context.SaveChangesAsync();
        return form;
    }

    public async Task<bool> UpdateDosageFormAsync(DosageForm form)
    {
        try
        {
            _context.DosageForms.Update(form);
            await _context.SaveChangesAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> DeleteDosageFormAsync(int id)
    {
        try
        {
            var form = await _context.DosageForms.FindAsync(id);
            if (form == null) return false;

            _context.DosageForms.Remove(form);
            await _context.SaveChangesAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    // Medication Supplier Management
    public async Task<List<MedicationSupplier>> GetAllSuppliersAsync()
    {
        return await _context.MedicationSuppliers.ToListAsync();
    }

    public async Task<MedicationSupplier?> GetSupplierByIdAsync(int id)
    {
        return await _context.MedicationSuppliers.FindAsync(id);
    }

    public async Task<MedicationSupplier> CreateSupplierAsync(MedicationSupplier supplier)
    {
        _context.MedicationSuppliers.Add(supplier);
        await _context.SaveChangesAsync();
        return supplier;
    }

    public async Task<bool> UpdateSupplierAsync(MedicationSupplier supplier)
    {
        try
        {
            supplier.UpdatedAt = DateTime.UtcNow;
            _context.MedicationSuppliers.Update(supplier);
            await _context.SaveChangesAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> DeleteSupplierAsync(int id)
    {
        try
        {
            var supplier = await _context.MedicationSuppliers.FindAsync(id);
            if (supplier == null) return false;

            _context.MedicationSuppliers.Remove(supplier);
            await _context.SaveChangesAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    // Medication Management
    public async Task<List<Medication>> GetAllMedicationsAsync()
    {
        return await _context.Medications
            .Include(m => m.DosageForm)
            .Include(m => m.Supplier)
            .Include(m => m.MedicationIngredients)
            .ThenInclude(mi => mi.ActiveIngredient)
            .ToListAsync();
    }

    public async Task<Medication?> GetMedicationByIdAsync(int id)
    {
        return await _context.Medications
            .Include(m => m.DosageForm)
            .Include(m => m.Supplier)
            .Include(m => m.MedicationIngredients)
            .ThenInclude(mi => mi.ActiveIngredient)
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<Medication> CreateMedicationAsync(Medication medication)
    {
        _context.Medications.Add(medication);
        await _context.SaveChangesAsync();
        return medication;
    }

    public async Task<bool> UpdateMedicationAsync(Medication medication)
    {
        try
        {
            medication.UpdatedAt = DateTime.UtcNow;
            _context.Medications.Update(medication);
            await _context.SaveChangesAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> DeleteMedicationAsync(int id)
    {
        try
        {
            var medication = await _context.Medications.FindAsync(id);
            if (medication == null) return false;

            _context.Medications.Remove(medication);
            await _context.SaveChangesAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<List<Medication>> GetMedicationsNearReorderLevelAsync()
    {
        // Returns medications within 10 units of reorder level
        return await _context.Medications
            .Where(m => m.QuantityOnHand <= m.ReorderLevel + 10 && m.QuantityOnHand > 0)
            .Include(m => m.DosageForm)
            .Include(m => m.Supplier)
            .ToListAsync();
    }

    // Doctor Management
    public async Task<List<Doctor>> GetAllDoctorsAsync()
    {
        return await _context.Doctors.ToListAsync();
    }

    public async Task<Doctor?> GetDoctorByIdAsync(int id)
    {
        return await _context.Doctors.FindAsync(id);
    }

    public async Task<Doctor> CreateDoctorAsync(Doctor doctor)
    {
        _context.Doctors.Add(doctor);
        await _context.SaveChangesAsync();
        return doctor;
    }

    public async Task<bool> UpdateDoctorAsync(Doctor doctor)
    {
        try
        {
            doctor.UpdatedAt = DateTime.UtcNow;
            _context.Doctors.Update(doctor);
            await _context.SaveChangesAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> DeleteDoctorAsync(int id)
    {
        try
        {
            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor == null) return false;

            _context.Doctors.Remove(doctor);
            await _context.SaveChangesAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    // Pharmacist User Management
    public async Task<List<Pharmacist>> GetAllPharmacistsAsync()
    {
        return await _context.Pharmacists.ToListAsync();
    }

    public async Task<Pharmacist?> GetPharmacistByIdAsync(int id)
    {
        return await _context.Pharmacists.FindAsync(id);
    }

    public async Task<Pharmacist> CreatePharmacistAsync(Pharmacist pharmacist, string temporaryPassword)
    {
        pharmacist.PasswordHash = _passwordHasher.HashPassword(temporaryPassword);
        pharmacist.FirstTimeLogin = true;
        pharmacist.Role = UserRole.Pharmacist;
        pharmacist.IsActive = true;

        _context.Pharmacists.Add(pharmacist);
        await _context.SaveChangesAsync();

        // TODO: Send email with temporary password
        return pharmacist;
    }

    public async Task<bool> UpdatePharmacistAsync(Pharmacist pharmacist)
    {
        try
        {
            _context.Pharmacists.Update(pharmacist);
            await _context.SaveChangesAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> DeletePharmacistAsync(int id)
    {
        try
        {
            var pharmacist = await _context.Pharmacists.FindAsync(id);
            if (pharmacist == null) return false;

            _context.Pharmacists.Remove(pharmacist);
            await _context.SaveChangesAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    // Stock Management
    public async Task<bool> UpdateMedicationStockAsync(int medicationId, int newQuantity)
    {
        try
        {
            var medication = await _context.Medications.FindAsync(medicationId);
            if (medication == null) return false;

            medication.QuantityOnHand = newQuantity;
            medication.UpdatedAt = DateTime.UtcNow;
            _context.Medications.Update(medication);
            await _context.SaveChangesAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> IncrementMedicationStockAsync(int medicationId, int quantityToAdd)
    {
        try
        {
            var medication = await _context.Medications.FindAsync(medicationId);
            if (medication == null) return false;

            medication.QuantityOnHand += quantityToAdd;
            medication.UpdatedAt = DateTime.UtcNow;
            _context.Medications.Update(medication);
            await _context.SaveChangesAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task<List<Medication>> GetLowStockMedicationsAsync()
    {
        return await _context.Medications
            .Where(m => m.QuantityOnHand <= m.ReorderLevel)
            .ToListAsync();
    }

    // Medication Orders
    public async Task<List<MedicationOrder>> GetAllMedicationOrdersAsync()
    {
        return await _context.MedicationOrders
            .Include(mo => mo.Supplier)
            .Include(mo => mo.Items)
            .ThenInclude(i => i.Medication)
            .ToListAsync();
    }

    public async Task<MedicationOrder?> GetMedicationOrderByIdAsync(int id)
    {
        return await _context.MedicationOrders
            .Include(mo => mo.Supplier)
            .Include(mo => mo.Items)
            .ThenInclude(i => i.Medication)
            .FirstOrDefaultAsync(mo => mo.Id == id);
    }

    public async Task<MedicationOrder> CreateMedicationOrderAsync(int supplierId, List<(int medicationId, int quantity)> items)
    {
        var supplier = await _context.MedicationSuppliers.FindAsync(supplierId);
        if (supplier == null)
            throw new Exception("Supplier not found");

        var orderNumber = GenerateOrderNumber();
        var order = new MedicationOrder
        {
            OrderNumber = orderNumber,
            SupplierId = supplierId,
            OrderDate = DateTime.UtcNow,
            Status = MedicationOrderStatus.Pending
        };

        foreach (var (medicationId, quantity) in items)
        {
            var medication = await _context.Medications.FindAsync(medicationId);
            if (medication == null) continue;

            var orderItem = new MedicationOrderItem
            {
                MedicationId = medicationId,
                QuantityOrdered = quantity,
                UnitPrice = medication.CurrentSalesPrice
            };

            order.Items.Add(orderItem);
        }

        _context.MedicationOrders.Add(order);
        await _context.SaveChangesAsync();

        // Send email to supplier
        var emailItems = order.Items.Select(i => new MedicationOrderDetail
        {
            MedicationName = i.Medication?.Name ?? "Unknown",
            Quantity = i.QuantityOrdered,
            UnitPrice = i.UnitPrice
        }).ToList();

        await _emailService.SendMedicationOrderEmailAsync(
            supplier.ContactPersonEmail,
            supplier.Name,
            emailItems,
            orderNumber
        );

        return order;
    }

    public async Task<bool> MarkMedicationOrderAsReceivedAsync(int orderId)
    {
        try
        {
            var order = await _context.MedicationOrders
                .Include(mo => mo.Items)
                .FirstOrDefaultAsync(mo => mo.Id == orderId);

            if (order == null) return false;

            order.Status = MedicationOrderStatus.Received;
            order.ReceivedDate = DateTime.UtcNow;
            order.UpdatedAt = DateTime.UtcNow;

            _context.MedicationOrders.Update(order);
            await _context.SaveChangesAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    private string GenerateOrderNumber()
    {
        return $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..8].ToUpper()}";
    }
}
