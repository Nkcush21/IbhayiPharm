using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using IbhayiPharm.Business.Services;
using IbhayiPharm.Models.Entities;

namespace IbhayiPharm.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PrescriptionsController : ControllerBase
{
    private readonly IPharmacistService _pharmacistService;
    private readonly ICustomerService _customerService;
    private readonly ILogger<PrescriptionsController> _logger;

    public PrescriptionsController(
        IPharmacistService pharmacistService,
        ICustomerService customerService,
        ILogger<PrescriptionsController> logger)
    {
        _pharmacistService = pharmacistService;
        _customerService = customerService;
        _logger = logger;
    }

    // Pharmacist: Get pending prescriptions
    [HttpGet("pending")]
    [Authorize(Roles = "Pharmacist")]
    public async Task<ActionResult<List<Prescription>>> GetPending()
    {
        try
        {
            var prescriptions = await _pharmacistService.GetPendingPrescriptionsAsync();
            return Ok(prescriptions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving pending prescriptions");
            return StatusCode(500, new { message = "Error retrieving prescriptions" });
        }
    }

    // Any role: Get prescription by ID
    [HttpGet("{id}")]
    public async Task<ActionResult<Prescription>> GetById(int id)
    {
        try
        {
            var prescription = await _pharmacistService.GetPrescriptionByIdAsync(id);
            if (prescription == null)
                return NotFound(new { message = "Prescription not found" });

            return Ok(prescription);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving prescription");
            return StatusCode(500, new { message = "Error retrieving prescription" });
        }
    }

    // Pharmacist: Load new prescription
    [HttpPost("load")]
    [Authorize(Roles = "Pharmacist")]
    public async Task<ActionResult> LoadPrescription([FromBody] LoadPrescriptionRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var pharmacistId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
            if (pharmacistId == 0)
                return Unauthorized();

            var doctor = await _pharmacistService.FindOrCreateDoctorAsync(
                request.DoctorFirstName,
                request.DoctorLastName,
                request.DoctorPracticeNumber,
                request.DoctorContactNumber,
                request.DoctorEmail
            );

            if (doctor == null)
                return BadRequest(new { message = "Error creating/finding doctor" });

            var medications = request.Medications.Select(m => (m.MedicationId, m.Quantity, m.Instructions, m.Repeats)).ToList();

            var prescription = await _pharmacistService.LoadPrescriptionAsync(
                request.CustomerId,
                doctor.Id,
                request.PdfPath,
                request.PrescriptionDate,
                medications
            );

            return CreatedAtAction(nameof(GetById), new { id = prescription.Id }, prescription);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading prescription");
            return StatusCode(500, new { message = "Error loading prescription" });
        }
    }

    // Pharmacist: Dispense prescription
    [HttpPost("{id}/dispense")]
    [Authorize(Roles = "Pharmacist")]
    public async Task<ActionResult> DispensePrescription(int id)
    {
        try
        {
            var pharmacistId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
            if (pharmacistId == 0)
                return Unauthorized();

            var (success, message) = await _pharmacistService.DispensePrescriptionAsync(id, pharmacistId);

            if (!success)
                return BadRequest(new { message });

            return Ok(new { message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error dispensing prescription");
            return StatusCode(500, new { message = "Error dispensing prescription" });
        }
    }

    // Pharmacist: Check patient allergies
    [HttpGet("{prescriptionId}/allergies")]
    [Authorize(Roles = "Pharmacist")]
    public async Task<ActionResult> CheckAllergies(int prescriptionId, [FromQuery] int medicationId)
    {
        try
        {
            var prescription = await _pharmacistService.GetPrescriptionByIdAsync(prescriptionId);
            if (prescription == null)
                return NotFound(new { message = "Prescription not found" });

            var (hasAllergy, conflicts) = await _pharmacistService.CheckPatientAllergiesAsync(
                prescription.CustomerId,
                medicationId
            );

            if (hasAllergy)
                return Ok(new { hasAllergy = true, allergies = conflicts, alert = "ALLERGY ALERT!" });

            return Ok(new { hasAllergy = false, message = "No allergies detected" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking allergies");
            return StatusCode(500, new { message = "Error checking allergies" });
        }
    }

    // Customer: Upload prescription
    [HttpPost("upload")]
    [Authorize(Roles = "Customer")]
    public async Task<ActionResult> UploadPrescription([FromBody] UploadPrescriptionRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var customerId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
            if (customerId == 0)
                return Unauthorized();

            // Create a new prescription (will be loaded by pharmacist)
            var prescription = new Prescription
            {
                CustomerId = customerId,
                DoctorId = request.DoctorId,
                PharmacistId = customerId, // Placeholder, will be set by pharmacist
                PrescriptionPdfPath = request.PdfPath,
                PrescriptionDate = DateTime.UtcNow,
                Status = PrescriptionStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            await _customerService.UploadPrescriptionAsync(customerId, request.PdfPath, request.DoctorId, new List<(int, int, string, int)>());

            return Ok(new { message = "Prescription uploaded successfully", prescriptionId = prescription.Id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error uploading prescription");
            return StatusCode(500, new { message = "Error uploading prescription" });
        }
    }

    // Customer: Get customer prescriptions
    [HttpGet("my-prescriptions")]
    [Authorize(Roles = "Customer")]
    public async Task<ActionResult<List<Prescription>>> GetMyPrescriptions()
    {
        try
        {
            var customerId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
            if (customerId == 0)
                return Unauthorized();

            var prescriptions = await _pharmacistService.GetPrescriptionsByCustomerIdAsync(customerId);
            return Ok(prescriptions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving customer prescriptions");
            return StatusCode(500, new { message = "Error retrieving prescriptions" });
        }
    }
}

public class LoadPrescriptionRequest
{
    public int CustomerId { get; set; }
    public string DoctorFirstName { get; set; } = string.Empty;
    public string DoctorLastName { get; set; } = string.Empty;
    public string DoctorPracticeNumber { get; set; } = string.Empty;
    public string DoctorContactNumber { get; set; } = string.Empty;
    public string DoctorEmail { get; set; } = string.Empty;
    public string PdfPath { get; set; } = string.Empty;
    public DateTime PrescriptionDate { get; set; }
    public List<PrescriptionMedicationRequest> Medications { get; set; } = new();
}

public class PrescriptionMedicationRequest
{
    public int MedicationId { get; set; }
    public int Quantity { get; set; }
    public string Instructions { get; set; } = string.Empty;
    public int Repeats { get; set; }
}

public class UploadPrescriptionRequest
{
    public int DoctorId { get; set; }
    public string PdfPath { get; set; } = string.Empty;
}
