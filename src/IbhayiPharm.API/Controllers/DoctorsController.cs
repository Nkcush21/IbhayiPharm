using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using IbhayiPharm.Business.Services;
using IbhayiPharm.Models.Entities;

namespace IbhayiPharm.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DoctorsController : ControllerBase
{
    private readonly IPharmacyManagerService _pharmacyManagerService;
    private readonly ILogger<DoctorsController> _logger;

    public DoctorsController(
        IPharmacyManagerService pharmacyManagerService,
        ILogger<DoctorsController> logger)
    {
        _pharmacyManagerService = pharmacyManagerService;
        _logger = logger;
    }

    // Any authenticated user: Get all doctors
    [HttpGet]
    public async Task<ActionResult<List<Doctor>>> GetAll()
    {
        try
        {
            var doctors = await _pharmacyManagerService.GetAllDoctorsAsync();
            return Ok(doctors ?? new List<Doctor>());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving doctors");
            return StatusCode(500, new { message = "Error retrieving doctors" });
        }
    }

    // Any authenticated user: Get doctor by ID
    [HttpGet("{id}")]
    public async Task<ActionResult<Doctor>> GetById(int id)
    {
        try
        {
            var doctor = await _pharmacyManagerService.GetDoctorByIdAsync(id);
            if (doctor == null)
                return NotFound(new { message = "Doctor not found" });

            return Ok(doctor);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving doctor");
            return StatusCode(500, new { message = "Error retrieving doctor" });
        }
    }

    // Manager: Create new doctor
    [HttpPost]
    [Authorize(Roles = "Manager")]
    public async Task<ActionResult> CreateDoctor([FromBody] CreateDoctorRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            if (string.IsNullOrWhiteSpace(request.FirstName) ||
                string.IsNullOrWhiteSpace(request.LastName) ||
                string.IsNullOrWhiteSpace(request.PracticeNumber))
                return BadRequest(new { message = "FirstName, LastName, and PracticeNumber are required" });

            var doctor = await _pharmacyManagerService.CreateDoctorAsync(
                request.FirstName,
                request.LastName,
                request.PracticeNumber,
                request.ContactNumber,
                request.Email,
                request.Specialization,
                request.PharmacyId
            );

            if (doctor == null)
                return BadRequest(new { message = "Doctor with this practice number already exists" });

            return CreatedAtAction(nameof(GetById), new { id = doctor.Id }, doctor);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating doctor");
            return StatusCode(500, new { message = "Error creating doctor" });
        }
    }

    // Manager: Update doctor
    [HttpPut("{id}")]
    [Authorize(Roles = "Manager")]
    public async Task<ActionResult> UpdateDoctor(int id, [FromBody] UpdateDoctorRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var doctor = await _pharmacyManagerService.GetDoctorByIdAsync(id);
            if (doctor == null)
                return NotFound(new { message = "Doctor not found" });

            doctor.FirstName = request.FirstName ?? doctor.FirstName;
            doctor.LastName = request.LastName ?? doctor.LastName;
            doctor.ContactNumber = request.ContactNumber ?? doctor.ContactNumber;
            doctor.Email = request.Email ?? doctor.Email;
            doctor.Specialization = request.Specialization ?? doctor.Specialization;

            var success = await _pharmacyManagerService.UpdateDoctorAsync(doctor);

            if (!success)
                return BadRequest(new { message = "Error updating doctor" });

            return Ok(new { message = "Doctor updated successfully", doctor });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating doctor");
            return StatusCode(500, new { message = "Error updating doctor" });
        }
    }

    // Manager: Delete doctor
    [HttpDelete("{id}")]
    [Authorize(Roles = "Manager")]
    public async Task<ActionResult> DeleteDoctor(int id)
    {
        try
        {
            var doctor = await _pharmacyManagerService.GetDoctorByIdAsync(id);
            if (doctor == null)
                return NotFound(new { message = "Doctor not found" });

            var success = await _pharmacyManagerService.DeleteDoctorAsync(id);

            if (!success)
                return BadRequest(new { message = "Error deleting doctor" });

            return Ok(new { message = "Doctor deleted successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting doctor");
            return StatusCode(500, new { message = "Error deleting doctor" });
        }
    }

    // Any authenticated user: Get doctor by practice number
    [HttpGet("practice/{practiceNumber}")]
    public async Task<ActionResult<Doctor>> GetByPracticeNumber(string practiceNumber)
    {
        try
        {
            var doctor = await _pharmacyManagerService.GetDoctorByPracticeNumberAsync(practiceNumber);
            if (doctor == null)
                return NotFound(new { message = "Doctor not found" });

            return Ok(doctor);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving doctor");
            return StatusCode(500, new { message = "Error retrieving doctor" });
        }
    }

    // Any authenticated user: Search doctors
    [HttpGet("search")]
    public async Task<ActionResult<List<Doctor>>> SearchDoctors([FromQuery] string query)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(query))
                return BadRequest(new { message = "Search query is required" });

            var doctors = await _pharmacyManagerService.SearchDoctorsAsync(query);
            return Ok(doctors ?? new List<Doctor>());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching doctors");
            return StatusCode(500, new { message = "Error searching doctors" });
        }
    }

    // Manager: Get doctors by specialization
    [HttpGet("specialization/{specialization}")]
    public async Task<ActionResult<List<Doctor>>> GetBySpecialization(string specialization)
    {
        try
        {
            var doctors = await _pharmacyManagerService.GetDoctorsBySpecializationAsync(specialization);
            return Ok(doctors ?? new List<Doctor>());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving doctors by specialization");
            return StatusCode(500, new { message = "Error retrieving doctors" });
        }
    }
}

public class CreateDoctorRequest
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PracticeNumber { get; set; } = string.Empty;
    public string? ContactNumber { get; set; }
    public string? Email { get; set; }
    public string? Specialization { get; set; }
    public int? PharmacyId { get; set; }
}

public class UpdateDoctorRequest
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? ContactNumber { get; set; }
    public string? Email { get; set; }
    public string? Specialization { get; set; }
}
