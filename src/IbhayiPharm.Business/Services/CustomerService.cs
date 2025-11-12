using IbhayiPharm.Data;
using IbhayiPharm.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace IbhayiPharm.Business.Services;

public interface ICustomerService
{
    // Prescription Management
    Task<Prescription> UploadPrescriptionAsync(int customerId, string pdfPath, int doctorId, List<(int medicationId, int quantity, string instructions, int repeats)> medications);
    Task<Order> RequestPrescriptionForDispensalAsync(int customerId, int prescriptionId);
    Task<List<Prescription>> GetCustomerPrescriptionsAsync(int customerId);
    Task<Prescription?> GetPrescriptionDetailsAsync(int prescriptionId, int customerId);
    
    // Repeat Management
    Task<List<PrescriptionMedication>> GetRemainingRepeatsAsync(int customerId, int prescriptionId);
    Task<int> GetRepeatCountAsync(int prescriptionId, int medicationId);
    Task<Order> RequestRepeatAsync(int customerId, int prescriptionId);
    
    // Order Management
    Task<List<Order>> GetCustomerOrdersAsync(int customerId);
    Task<Order?> GetOrderDetailsAsync(int orderId, int customerId);
    
    // Reporting
    Task<byte[]> GenerateCustomerReportAsync(int customerId, DateTime startDate, DateTime endDate, string groupBy = "patient");
}

public class CustomerService : ICustomerService
{
    private readonly PharmacyDbContext _context;
    private readonly IEmailService _emailService;

    public CustomerService(
        PharmacyDbContext context,
        IEmailService emailService)
    {
        _context = context;
        _emailService = emailService;
    }

    public async Task<Prescription> UploadPrescriptionAsync(
        int customerId, 
        string pdfPath, 
        int doctorId,
        List<(int medicationId, int quantity, string instructions, int repeats)> medications)
    {
        var customer = await _context.Customers.FindAsync(customerId);
        if (customer == null)
            throw new Exception("Customer not found");

        var prescription = new Prescription
        {
            CustomerId = customerId,
            DoctorId = doctorId,
            PharmacistId = 1, // Will be assigned when pharmacist processes it
            PrescriptionPdfPath = pdfPath,
            PrescriptionDate = DateTime.UtcNow,
            Status = PrescriptionStatus.Pending,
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

    public async Task<Order> RequestPrescriptionForDispensalAsync(int customerId, int prescriptionId)
    {
        var prescription = await _context.Prescriptions.FindAsync(prescriptionId);
        if (prescription == null || prescription.CustomerId != customerId)
            throw new Exception("Prescription not found or does not belong to customer");

        var orderNumber = GenerateOrderNumber();
        var order = new Order
        {
            OrderNumber = orderNumber,
            CustomerId = customerId,
            OrderDate = DateTime.UtcNow,
            Status = OrderStatus.Processing,
            TotalAmount = prescription.TotalAmount
        };

        var orderItem = new OrderItem
        {
            PrescriptionId = prescriptionId,
            OrderDate = DateTime.UtcNow
        };

        order.Items.Add(orderItem);

        _context.Orders.Add(order);
        prescription.Status = PrescriptionStatus.Submitted;
        _context.Prescriptions.Update(prescription);
        await _context.SaveChangesAsync();

        return order;
    }

    public async Task<List<Prescription>> GetCustomerPrescriptionsAsync(int customerId)
    {
        return await _context.Prescriptions
            .Where(p => p.CustomerId == customerId)
            .Include(p => p.Doctor)
            .Include(p => p.Medications)
            .ThenInclude(pm => pm.Medication)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<Prescription?> GetPrescriptionDetailsAsync(int prescriptionId, int customerId)
    {
        return await _context.Prescriptions
            .Where(p => p.Id == prescriptionId && p.CustomerId == customerId)
            .Include(p => p.Doctor)
            .Include(p => p.Medications)
            .ThenInclude(pm => pm.Medication)
            .FirstOrDefaultAsync();
    }

    public async Task<List<PrescriptionMedication>> GetRemainingRepeatsAsync(int customerId, int prescriptionId)
    {
        return await _context.PrescriptionMedications
            .Where(pm => pm.Prescription!.CustomerId == customerId && 
                        pm.PrescriptionId == prescriptionId &&
                        pm.RemainingRepeats > 0)
            .Include(pm => pm.Medication)
            .ToListAsync();
    }

    public async Task<int> GetRepeatCountAsync(int prescriptionId, int medicationId)
    {
        var prescriptionMed = await _context.PrescriptionMedications
            .FirstOrDefaultAsync(pm => pm.PrescriptionId == prescriptionId && 
                                       pm.MedicationId == medicationId);

        return prescriptionMed?.RemainingRepeats ?? 0;
    }

    public async Task<Order> RequestRepeatAsync(int customerId, int prescriptionId)
    {
        var prescription = await _context.Prescriptions
            .Include(p => p.Medications)
            .FirstOrDefaultAsync(p => p.Id == prescriptionId && p.CustomerId == customerId);

        if (prescription == null)
            throw new Exception("Prescription not found");

        // Check if any medications have remaining repeats
        var hasRepeats = prescription.Medications.Any(pm => pm.RemainingRepeats > 0);
        if (!hasRepeats)
            throw new Exception("No repeats remaining for this prescription");

        var orderNumber = GenerateOrderNumber();
        var order = new Order
        {
            OrderNumber = orderNumber,
            CustomerId = customerId,
            OrderDate = DateTime.UtcNow,
            Status = OrderStatus.Processing,
            TotalAmount = prescription.TotalAmount
        };

        var orderItem = new OrderItem
        {
            PrescriptionId = prescriptionId,
            OrderDate = DateTime.UtcNow
        };

        order.Items.Add(orderItem);

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        return order;
    }

    public async Task<List<Order>> GetCustomerOrdersAsync(int customerId)
    {
        return await _context.Orders
            .Where(o => o.CustomerId == customerId)
            .Include(o => o.Items)
            .ThenInclude(oi => oi.Prescription)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();
    }

    public async Task<Order?> GetOrderDetailsAsync(int orderId, int customerId)
    {
        return await _context.Orders
            .Where(o => o.Id == orderId && o.CustomerId == customerId)
            .Include(o => o.Items)
            .ThenInclude(oi => oi.Prescription)
            .ThenInclude(p => p!.Medications)
            .FirstOrDefaultAsync();
    }

    public async Task<byte[]> GenerateCustomerReportAsync(int customerId, DateTime startDate, DateTime endDate, string groupBy = "patient")
    {
        var prescriptions = await _context.Prescriptions
            .Where(p => p.CustomerId == customerId && 
                   p.CreatedAt >= startDate && 
                   p.CreatedAt <= endDate)
            .Include(p => p.Doctor)
            .Include(p => p.Medications)
            .ThenInclude(pm => pm.Medication)
            .ToListAsync();

        // TODO: Generate PDF report based on groupBy parameter
        // For now, return empty byte array
        return Array.Empty<byte>();
    }

    private string GenerateOrderNumber()
    {
        return $"CUST-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..8].ToUpper()}";
    }
}
