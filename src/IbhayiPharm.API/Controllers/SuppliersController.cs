using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using IbhayiPharm.Business.Services;
using IbhayiPharm.Models.Entities;

namespace IbhayiPharm.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Manager")]
public class SuppliersController : ControllerBase
{
    private readonly IPharmacyManagerService _pharmacyManagerService;
    private readonly ILogger<SuppliersController> _logger;

    public SuppliersController(
        IPharmacyManagerService pharmacyManagerService,
        ILogger<SuppliersController> logger)
    {
        _pharmacyManagerService = pharmacyManagerService;
        _logger = logger;
    }

    // Manager: Get all suppliers
    [HttpGet]
    public async Task<ActionResult<List<MedicationSupplier>>> GetAll()
    {
        try
        {
            var suppliers = await _pharmacyManagerService.GetAllSuppliersAsync();
            return Ok(suppliers ?? new List<MedicationSupplier>());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving suppliers");
            return StatusCode(500, new { message = "Error retrieving suppliers" });
        }
    }

    // Manager: Get supplier by ID
    [HttpGet("{id}")]
    public async Task<ActionResult<MedicationSupplier>> GetById(int id)
    {
        try
        {
            var supplier = await _pharmacyManagerService.GetSupplierByIdAsync(id);
            if (supplier == null)
                return NotFound(new { message = "Supplier not found" });

            return Ok(supplier);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving supplier");
            return StatusCode(500, new { message = "Error retrieving supplier" });
        }
    }

    // Manager: Create new supplier
    [HttpPost]
    public async Task<ActionResult> CreateSupplier([FromBody] CreateSupplierRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            if (string.IsNullOrWhiteSpace(request.SupplierName) ||
                string.IsNullOrWhiteSpace(request.ContactPerson))
                return BadRequest(new { message = "SupplierName and ContactPerson are required" });

            var supplier = await _pharmacyManagerService.CreateSupplierAsync(
                request.SupplierName,
                request.ContactPerson,
                request.ContactNumber,
                request.Email,
                request.PhysicalAddress,
                request.DeliveryLeadTime
            );

            if (supplier == null)
                return BadRequest(new { message = "Error creating supplier" });

            return CreatedAtAction(nameof(GetById), new { id = supplier.Id }, supplier);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating supplier");
            return StatusCode(500, new { message = "Error creating supplier" });
        }
    }

    // Manager: Update supplier
    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateSupplier(int id, [FromBody] UpdateSupplierRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var supplier = await _pharmacyManagerService.GetSupplierByIdAsync(id);
            if (supplier == null)
                return NotFound(new { message = "Supplier not found" });

            supplier.SupplierName = request.SupplierName ?? supplier.SupplierName;
            supplier.ContactPerson = request.ContactPerson ?? supplier.ContactPerson;
            supplier.ContactNumber = request.ContactNumber ?? supplier.ContactNumber;
            supplier.Email = request.Email ?? supplier.Email;
            supplier.PhysicalAddress = request.PhysicalAddress ?? supplier.PhysicalAddress;
            supplier.DeliveryLeadTime = request.DeliveryLeadTime ?? supplier.DeliveryLeadTime;

            var success = await _pharmacyManagerService.UpdateSupplierAsync(supplier);

            if (!success)
                return BadRequest(new { message = "Error updating supplier" });

            return Ok(new { message = "Supplier updated successfully", supplier });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating supplier");
            return StatusCode(500, new { message = "Error updating supplier" });
        }
    }

    // Manager: Delete supplier
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteSupplier(int id)
    {
        try
        {
            var supplier = await _pharmacyManagerService.GetSupplierByIdAsync(id);
            if (supplier == null)
                return NotFound(new { message = "Supplier not found" });

            var success = await _pharmacyManagerService.DeleteSupplierAsync(id);

            if (!success)
                return BadRequest(new { message = "Error deleting supplier" });

            return Ok(new { message = "Supplier deleted successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting supplier");
            return StatusCode(500, new { message = "Error deleting supplier" });
        }
    }

    // Manager: Get supplier contact details
    [HttpGet("{id}/contact")]
    public async Task<ActionResult> GetContactDetails(int id)
    {
        try
        {
            var supplier = await _pharmacyManagerService.GetSupplierByIdAsync(id);
            if (supplier == null)
                return NotFound(new { message = "Supplier not found" });

            return Ok(new
            {
                supplierId = supplier.Id,
                supplierName = supplier.SupplierName,
                contactPerson = supplier.ContactPerson,
                contactNumber = supplier.ContactNumber,
                email = supplier.Email,
                physicalAddress = supplier.PhysicalAddress
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving supplier contact details");
            return StatusCode(500, new { message = "Error retrieving contact details" });
        }
    }

    // Manager: Search suppliers
    [HttpGet("search")]
    public async Task<ActionResult<List<MedicationSupplier>>> SearchSuppliers([FromQuery] string query)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(query))
                return BadRequest(new { message = "Search query is required" });

            var suppliers = await _pharmacyManagerService.SearchSuppliersAsync(query);
            return Ok(suppliers ?? new List<MedicationSupplier>());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching suppliers");
            return StatusCode(500, new { message = "Error searching suppliers" });
        }
    }

    // Manager: Get suppliers by delivery lead time
    [HttpGet("leadtime/{leadTimeInDays}")]
    public async Task<ActionResult<List<MedicationSupplier>>> GetByLeadTime(int leadTimeInDays)
    {
        try
        {
            if (leadTimeInDays <= 0)
                return BadRequest(new { message = "Lead time must be greater than 0" });

            var suppliers = await _pharmacyManagerService.GetSuppliersByLeadTimeAsync(leadTimeInDays);
            return Ok(suppliers ?? new List<MedicationSupplier>());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving suppliers by lead time");
            return StatusCode(500, new { message = "Error retrieving suppliers" });
        }
    }

    // Manager: Get supplier medications
    [HttpGet("{id}/medications")]
    public async Task<ActionResult> GetSupplierMedications(int id)
    {
        try
        {
            var supplier = await _pharmacyManagerService.GetSupplierByIdAsync(id);
            if (supplier == null)
                return NotFound(new { message = "Supplier not found" });

            var medications = await _pharmacyManagerService.GetSupplierMedicationsAsync(id);
            return Ok(medications ?? new List<Medication>());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving supplier medications");
            return StatusCode(500, new { message = "Error retrieving medications" });
        }
    }
}

public class CreateSupplierRequest
{
    public string SupplierName { get; set; } = string.Empty;
    public string ContactPerson { get; set; } = string.Empty;
    public string? ContactNumber { get; set; }
    public string? Email { get; set; }
    public string? PhysicalAddress { get; set; }
    public int? DeliveryLeadTime { get; set; }
}

public class UpdateSupplierRequest
{
    public string? SupplierName { get; set; }
    public string? ContactPerson { get; set; }
    public string? ContactNumber { get; set; }
    public string? Email { get; set; }
    public string? PhysicalAddress { get; set; }
    public int? DeliveryLeadTime { get; set; }
}
