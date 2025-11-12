using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using IbhayiPharm.Business.Services;
using IbhayiPharm.Models.Entities;

namespace IbhayiPharm.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Manager")]
public class MedicationsController : ControllerBase
{
    private readonly IPharmacyManagerService _service;
    private readonly ILogger<MedicationsController> _logger;

    public MedicationsController(IPharmacyManagerService service, ILogger<MedicationsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<Medication>>> GetAll()
    {
        try
        {
            var medications = await _service.GetAllMedicationsAsync();
            return Ok(medications);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving medications");
            return StatusCode(500, new { message = "Error retrieving medications" });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Medication>> GetById(int id)
    {
        try
        {
            var medication = await _service.GetMedicationByIdAsync(id);
            if (medication == null)
                return NotFound(new { message = "Medication not found" });

            return Ok(medication);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving medication");
            return StatusCode(500, new { message = "Error retrieving medication" });
        }
    }

    [HttpPost]
    public async Task<ActionResult<Medication>> Create([FromBody] CreateMedicationRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var medication = new Medication
            {
                Name = request.Name,
                Schedule = request.Schedule,
                DosageFormId = request.DosageFormId,
                SupplierId = request.SupplierId,
                CurrentSalesPrice = request.CurrentSalesPrice,
                ReorderLevel = request.ReorderLevel,
                QuantityOnHand = request.QuantityOnHand
            };

            var created = await _service.CreateMedicationAsync(medication);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating medication");
            return StatusCode(500, new { message = "Error creating medication" });
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(int id, [FromBody] UpdateMedicationRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var medication = await _service.GetMedicationByIdAsync(id);
            if (medication == null)
                return NotFound(new { message = "Medication not found" });

            medication.Name = request.Name ?? medication.Name;
            medication.Schedule = request.Schedule ?? medication.Schedule;
            medication.CurrentSalesPrice = request.CurrentSalesPrice ?? medication.CurrentSalesPrice;
            medication.ReorderLevel = request.ReorderLevel ?? medication.ReorderLevel;
            medication.UpdatedAt = DateTime.UtcNow;

            var success = await _service.UpdateMedicationAsync(medication);
            if (!success)
                return BadRequest(new { message = "Failed to update medication" });

            return Ok(new { message = "Medication updated successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating medication");
            return StatusCode(500, new { message = "Error updating medication" });
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        try
        {
            var success = await _service.DeleteMedicationAsync(id);
            if (!success)
                return NotFound(new { message = "Medication not found" });

            return Ok(new { message = "Medication deleted successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting medication");
            return StatusCode(500, new { message = "Error deleting medication" });
        }
    }

    [HttpGet("reorder-level/near")]
    public async Task<ActionResult<List<Medication>>> GetNearReorderLevel()
    {
        try
        {
            var medications = await _service.GetMedicationsNearReorderLevelAsync();
            return Ok(medications);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving near reorder level medications");
            return StatusCode(500, new { message = "Error retrieving medications" });
        }
    }

    [HttpPost("{id}/stock/update")]
    public async Task<ActionResult> UpdateStock(int id, [FromBody] UpdateStockRequest request)
    {
        try
        {
            var success = await _service.UpdateMedicationStockAsync(id, request.Quantity);
            if (!success)
                return NotFound(new { message = "Medication not found" });

            return Ok(new { message = "Stock updated successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating stock");
            return StatusCode(500, new { message = "Error updating stock" });
        }
    }

    [HttpPost("{id}/stock/increment")]
    public async Task<ActionResult> IncrementStock(int id, [FromBody] UpdateStockRequest request)
    {
        try
        {
            var success = await _service.IncrementMedicationStockAsync(id, request.Quantity);
            if (!success)
                return NotFound(new { message = "Medication not found" });

            return Ok(new { message = "Stock incremented successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error incrementing stock");
            return StatusCode(500, new { message = "Error incrementing stock" });
        }
    }
}

public class CreateMedicationRequest
{
    public string Name { get; set; } = string.Empty;
    public int Schedule { get; set; }
    public int DosageFormId { get; set; }
    public int SupplierId { get; set; }
    public decimal CurrentSalesPrice { get; set; }
    public int ReorderLevel { get; set; }
    public int QuantityOnHand { get; set; }
}

public class UpdateMedicationRequest
{
    public string? Name { get; set; }
    public int? Schedule { get; set; }
    public decimal? CurrentSalesPrice { get; set; }
    public int? ReorderLevel { get; set; }
}

public class UpdateStockRequest
{
    public int Quantity { get; set; }
}
