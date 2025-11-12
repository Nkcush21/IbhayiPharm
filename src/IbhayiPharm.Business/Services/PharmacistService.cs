using IbhayiPharm.Data;
using IbhayiPharm.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace IbhayiPharm.Business.Services;

public interface IPharmacistService
{
    // Prescription Loading
    Task<Prescription> LoadPrescriptionAsync(int customerId, int doctorId, string pdfPath, DateTime prescriptionDate, List<(int medicationId, int quantity, string instructions, int repeats)> medications);
    Task<Doctor?> FindOrCreateDoctorAsync(string name, string surname, string practiceNumber, string contactNumber, string email);
    
    // Prescription Dispensing
    Task<(bool success, string message)> DispenseMedicationAsync(int prescriptionId, int medicationId, int quantityDispensed, int pharmacistId);
    Task<(bool success, string message)> DispensePrescriptionAsync(int prescriptionId, int pharmacistId);
    
    // Prescription Viewing
    Task<Prescription?> GetPrescriptionByIdAsync(int id);
    Task<List<Prescription>> GetPrescriptionsByCustomerIdAsync(int customerId);
    Task<List<Prescription>> GetPendingPrescriptionsAsync();
    
    // Allergy Checking
    Task<(bool hasAllergy, List<string> allergyConflicts)> CheckPatientAllergiesAsync(int customerId, int medicationId);
    
    // Reports
    Task<byte[]> GeneratePharmacistReportAsync(int pharmacistId, DateTime startDate, DateTime endDate, string groupBy = "patient");
}

public class PharmacistService : IPharmacistService
{
    private readonly PharmacyDbContext _context;
    private readonly IEmailService _emailService;

    public PharmacistService(
        PharmacyDbContext context,
        IEmailService emailService)
    {
        _context = context;
        _emailService = emailService;
    }

    public async Task<Prescription> LoadPrescriptionAsync(
        int customerId, 
        int doctorId, 
        string pdfPath, 
        DateTime prescriptionDate,
        List<(int medicationId, int quantity, string instructions, int repeats)> medications)
    {
        var prescription = new Prescription
        {
            CustomerId = customerId,
            DoctorId = doctorId,
            PharmacistId = customerId, // Will be set by controller
            PrescriptionPdfPath = pdfPath,
            PrescriptionDate = prescriptionDate,
            Status = PrescriptionStatus.Submitted,
            CreatedAt = DateTime.UtcNow
        };

        foreach (var (medicationId, quantity, instructions, repeats) in medications)
        {
            var medication = await _context.Medications.FindAsync(medicationId);
            if (medication == null) continue;

            var prescriptionMed = new PrescriptionMedication
            {
                MedicationId = medicationId,
                Quantity = quantity,
                Instructions = instructions,
                NumberOfRepeats = repeats,
                RemainingRepeats = repeats
            };

            prescription.Medications.Add(prescriptionMed);
            prescription.TotalAmount += medication.CurrentSalesPrice * quantity;
        }

        _context.Prescriptions.Add(prescription);
        await _context.SaveChangesAsync();

        return prescription;
    }

    public async Task<Doctor?> FindOrCreateDoctorAsync(
        string name, 
        string surname, 
        string practiceNumber, 
        string contactNumber, 
        string email)
    {
        var existingDoctor = await _context.Doctors
            .FirstOrDefaultAsync(d => d.PracticeNumber == practiceNumber);

        if (existingDoctor != null)
            return existingDoctor;

        var newDoctor = new Doctor
        {
            Name = name,
            Surname = surname,
            PracticeNumber = practiceNumber,
            ContactNumber = contactNumber,
            EmailAddress = email,
            CreatedAt = DateTime.UtcNow
        };

        _context.Doctors.Add(newDoctor);
        await _context.SaveChangesAsync();

        return newDoctor;
    }

    public async Task<(bool success, string message)> DispenseMedicationAsync(
        int prescriptionId, 
        int medicationId, 
        int quantityDispensed, 
        int pharmacistId)
    {
        try
        {
            var prescription = await _context.Prescriptions
                .Include(p => p.Customer)
                .Include(p => p.Medications)
                .FirstOrDefaultAsync(p => p.Id == prescriptionId);

            if (prescription == null)
                return (false, "Prescription not found");

            var medication = await _context.Medications.FindAsync(medicationId);
            if (medication == null)
                return (false, "Medication not found");

            // Check allergy
            if (prescription.Customer != null)
            {
                var (hasAllergy, allergies) = await CheckPatientAllergiesAsync(prescription.CustomerId, medicationId);
                if (hasAllergy)
                    return (false, $"ALLERGY ALERT: Patient is allergic to: {string.Join(", ", allergies)}");
            }

            // Check stock
            if (medication.QuantityOnHand < quantityDispensed)
                return (false, $"Insufficient stock. Available: {medication.QuantityOnHand}, Required: {quantityDispensed}");

            // Check repeats for repeat prescriptions
            var prescriptionMed = prescription.Medications.FirstOrDefault(pm => pm.MedicationId == medicationId);
            if (prescriptionMed != null && prescriptionMed.NumberOfRepeats > 0)
            {
                if (prescriptionMed.RemainingRepeats <= 0)
                    return (false, "No repeats remaining for this medication");

                prescriptionMed.RemainingRepeats--;
            }

            // Create dispensing record
            var dispensing = new Dispensing
            {
                PrescriptionId = prescriptionId,
                MedicationId = medicationId,
                PharmacistId = pharmacistId,
                QuantityDispensed = quantityDispensed,
                DispensingDate = DateTime.UtcNow,
                Status = DispensingStatus.Dispensed
            };

            // Update stock
            medication.QuantityOnHand -= quantityDispensed;
            medication.UpdatedAt = DateTime.UtcNow;

            _context.Dispensings.Add(dispensing);
            _context.Medications.Update(medication);
            _context.PrescriptionMedications.Update(prescriptionMed!);
            await _context.SaveChangesAsync();

            return (true, "Medication dispensed successfully");
        }
        catch (Exception ex)
        {
            return (false, $"Error dispensing medication: {ex.Message}");
        }
    }

    public async Task<(bool success, string message)> DispensePrescriptionAsync(int prescriptionId, int pharmacistId)
    {
        try
        {
            var prescription = await _context.Prescriptions
                .Include(p => p.Customer)
                .Include(p => p.Medications)
                .FirstOrDefaultAsync(p => p.Id == prescriptionId);

            if (prescription == null)
                return (false, "Prescription not found");

            // Check all medications for stock
            foreach (var med in prescription.Medications)
            {
                var medication = await _context.Medications.FindAsync(med.MedicationId);
                if (medication?.QuantityOnHand < med.Quantity)
                    return (false, $"Insufficient stock for {medication?.Name}");
            }

            // Dispense all medications
            foreach (var med in prescription.Medications)
            {
                var (success, message) = await DispenseMedicationAsync(
                    prescriptionId,
                    med.MedicationId,
                    med.Quantity,
                    pharmacistId
                );

                if (!success)
                    return (false, message);
            }

            prescription.Status = PrescriptionStatus.ReadyForCollection;
            prescription.ReadyForCollectionDate = DateTime.UtcNow;
            _context.Prescriptions.Update(prescription);
            await _context.SaveChangesAsync();

            // Send notification email
            if (prescription.Customer != null)
            {
                await _emailService.SendPrescriptionReadyEmailAsync(
                    prescription.Customer.Email,
                    $"{prescription.Customer.FirstName} {prescription.Customer.LastName}",
                    prescriptionId
                );
            }

            return (true, "Prescription dispensed and customer notified");
        }
        catch (Exception ex)
        {
            return (false, $"Error: {ex.Message}");
        }
    }

    public async Task<Prescription?> GetPrescriptionByIdAsync(int id)
    {
        return await _context.Prescriptions
            .Include(p => p.Customer)
            .Include(p => p.Doctor)
            .Include(p => p.Medications)
            .ThenInclude(pm => pm.Medication)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<List<Prescription>> GetPrescriptionsByCustomerIdAsync(int customerId)
    {
        return await _context.Prescriptions
            .Where(p => p.CustomerId == customerId)
            .Include(p => p.Doctor)
            .Include(p => p.Medications)
            .ThenInclude(pm => pm.Medication)
            .ToListAsync();
    }

    public async Task<List<Prescription>> GetPendingPrescriptionsAsync()
    {
        return await _context.Prescriptions
            .Where(p => p.Status == PrescriptionStatus.Submitted)
            .Include(p => p.Customer)
            .Include(p => p.Doctor)
            .Include(p => p.Medications)
            .ToListAsync();
    }

    public async Task<(bool hasAllergy, List<string> allergyConflicts)> CheckPatientAllergiesAsync(int customerId, int medicationId)
    {
        var customer = await _context.Customers.FindAsync(customerId);
        if (customer == null || string.IsNullOrEmpty(customer.Allergies))
            return (false, new List<string>());

        var medication = await _context.Medications
            .Include(m => m.MedicationIngredients)
            .ThenInclude(mi => mi.ActiveIngredient)
            .FirstOrDefaultAsync(m => m.Id == medicationId);

        if (medication == null)
            return (false, new List<string>());

        var allergyList = customer.Allergies.Split(',').Select(a => a.Trim()).ToList();
        var conflicts = medication.MedicationIngredients
            .Where(mi => allergyList.Contains(mi.ActiveIngredient?.Name ?? ""))
            .Select(mi => mi.ActiveIngredient?.Name ?? "Unknown")
            .ToList();

        return (conflicts.Count > 0, conflicts);
    }

    public async Task<byte[]> GeneratePharmacistReportAsync(int pharmacistId, DateTime startDate, DateTime endDate, string groupBy = "patient")
    {
        var dispensings = await _context.Dispensings
            .Where(d => d.PharmacistId == pharmacistId && 
                   d.DispensingDate >= startDate && 
                   d.DispensingDate <= endDate)
            .Include(d => d.Prescription)
            .ThenInclude(p => p.Customer)
            .Include(d => d.Medication)
            .ToListAsync();

        // TODO: Generate PDF report based on groupBy parameter
        // For now, return empty byte array
        return Array.Empty<byte>();
    }
}
