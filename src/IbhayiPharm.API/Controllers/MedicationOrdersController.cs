using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using IbhayiPharm.Business.Services;
using IbhayiPharm.Models.Entities;

namespace IbhayiPharm.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MedicationOrdersController : ControllerBase
{
    private readonly IPharmacyManagerService _pharmacyManagerService;
    private readonly ILogger<MedicationOrdersController> _logger;

    public MedicationOrdersController(
        IPharmacyManagerService pharmacyManagerService,
        ILogger<MedicationOrdersController> logger)
    {
        _pharmacyManagerService = pharmacyManagerService;
        _logger = logger;
    }

    // Manager: Get all medication orders
    [HttpGet]
    [Authorize(Roles = "Manager")]
    public async Task<ActionResult<List<MedicationOrder>>> GetAll(
        [FromQuery] MedicationOrderStatus? status = null)
    {
        try
        {
            var orders = await _pharmacyManagerService.GetMedicationOrdersAsync(status);
            return Ok(orders ?? new List<MedicationOrder>());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving medication orders");
            return StatusCode(500, new { message = "Error retrieving medication orders" });
        }
    }

    // Manager: Get medication order by ID
    [HttpGet("{id}")]
    [Authorize(Roles = "Manager")]
    public async Task<ActionResult<MedicationOrder>> GetById(int id)
    {
        try
        {
            var order = await _pharmacyManagerService.GetMedicationOrderByIdAsync(id);
            if (order == null)
                return NotFound(new { message = "Medication order not found" });

            return Ok(order);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving medication order");
            return StatusCode(500, new { message = "Error retrieving medication order" });
        }
    }

    // Manager: Create new medication order
    [HttpPost]
    [Authorize(Roles = "Manager")]
    public async Task<ActionResult> CreateOrder([FromBody] CreateMedicationOrderRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            if (request.SupplierId <= 0 || request.Items?.Count == 0)
                return BadRequest(new { message = "SupplierId and Items are required" });

            var medicationOrder = await _pharmacyManagerService.CreateMedicationOrderAsync(
                request.SupplierId,
                request.Items.Select(i => (i.MedicationId, i.QuantityOrdered)).ToList(),
                request.PharmacyId
            );

            if (medicationOrder == null)
                return BadRequest(new { message = "Error creating medication order" });

            return CreatedAtAction(nameof(GetById), new { id = medicationOrder.Id }, medicationOrder);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating medication order");
            return StatusCode(500, new { message = "Error creating medication order" });
        }
    }

    // Manager: Mark medication order as received
    [HttpPost("{id}/receive")]
    [Authorize(Roles = "Manager")]
    public async Task<ActionResult> ReceiveOrder(int id, [FromBody] ReceiveMedicationOrderRequest request)
    {
        try
        {
            var success = await _pharmacyManagerService.ReceiveMedicationOrderAsync(
                id,
                request.Items.Select(i => (i.MedicationId, i.QuantityReceived)).ToList(),
                request.ReceivedDate
            );

            if (!success)
                return BadRequest(new { message = "Error receiving medication order" });

            return Ok(new { message = "Medication order received successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error receiving medication order");
            return StatusCode(500, new { message = "Error receiving medication order" });
        }
    }

    // Manager: Get medication order items
    [HttpGet("{id}/items")]
    [Authorize(Roles = "Manager")]
    public async Task<ActionResult<List<MedicationOrderItem>>> GetOrderItems(int id)
    {
        try
        {
            var items = await _pharmacyManagerService.GetMedicationOrderItemsAsync(id);
            if (items == null)
                return NotFound(new { message = "Medication order not found" });

            return Ok(items);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving medication order items");
            return StatusCode(500, new { message = "Error retrieving medication order items" });
        }
    }

    // Manager: Get pending medication orders
    [HttpGet("status/pending")]
    [Authorize(Roles = "Manager")]
    public async Task<ActionResult<List<MedicationOrder>>> GetPending()
    {
        try
        {
            var orders = await _pharmacyManagerService.GetMedicationOrdersAsync(MedicationOrderStatus.Pending);
            return Ok(orders ?? new List<MedicationOrder>());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving pending medication orders");
            return StatusCode(500, new { message = "Error retrieving pending orders" });
        }
    }

    // Manager: Get received medication orders
    [HttpGet("status/received")]
    [Authorize(Roles = "Manager")]
    public async Task<ActionResult<List<MedicationOrder>>> GetReceived()
    {
        try
        {
            var orders = await _pharmacyManagerService.GetMedicationOrdersAsync(MedicationOrderStatus.Received);
            return Ok(orders ?? new List<MedicationOrder>());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving received medication orders");
            return StatusCode(500, new { message = "Error retrieving received orders" });
        }
    }

    // Manager: Update medication order status
    [HttpPut("{id}/status")]
    [Authorize(Roles = "Manager")]
    public async Task<ActionResult> UpdateOrderStatus(int id, [FromBody] UpdateMedicationOrderStatusRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var success = await _pharmacyManagerService.UpdateMedicationOrderStatusAsync(id, request.Status);

            if (!success)
                return BadRequest(new { message = "Error updating medication order status" });

            return Ok(new { message = "Medication order status updated successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating medication order status");
            return StatusCode(500, new { message = "Error updating status" });
        }
    }

    // Manager: Cancel medication order
    [HttpPost("{id}/cancel")]
    [Authorize(Roles = "Manager")]
    public async Task<ActionResult> CancelOrder(int id)
    {
        try
        {
            var success = await _pharmacyManagerService.CancelMedicationOrderAsync(id);

            if (!success)
                return BadRequest(new { message = "Error canceling medication order" });

            return Ok(new { message = "Medication order cancelled successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error canceling medication order");
            return StatusCode(500, new { message = "Error canceling medication order" });
        }
    }

    // Manager: Get medication orders by supplier
    [HttpGet("supplier/{supplierId}")]
    [Authorize(Roles = "Manager")]
    public async Task<ActionResult<List<MedicationOrder>>> GetBySupplier(int supplierId)
    {
        try
        {
            var orders = await _pharmacyManagerService.GetMedicationOrdersBySupplierAsync(supplierId);
            return Ok(orders ?? new List<MedicationOrder>());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving medication orders by supplier");
            return StatusCode(500, new { message = "Error retrieving orders" });
        }
    }

    // Manager: Get medication orders statistics
    [HttpGet("statistics/summary")]
    [Authorize(Roles = "Manager")]
    public async Task<ActionResult> GetOrderStatistics()
    {
        try
        {
            var pending = await _pharmacyManagerService.GetMedicationOrdersAsync(MedicationOrderStatus.Pending);
            var received = await _pharmacyManagerService.GetMedicationOrdersAsync(MedicationOrderStatus.Received);
            var cancelled = await _pharmacyManagerService.GetMedicationOrdersAsync(MedicationOrderStatus.Cancelled);

            return Ok(new
            {
                totalOrders = (pending?.Count ?? 0) + (received?.Count ?? 0) + (cancelled?.Count ?? 0),
                pending = pending?.Count ?? 0,
                received = received?.Count ?? 0,
                cancelled = cancelled?.Count ?? 0
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving medication order statistics");
            return StatusCode(500, new { message = "Error retrieving statistics" });
        }
    }

    // Manager: Get overdue medication orders
    [HttpGet("status/overdue")]
    [Authorize(Roles = "Manager")]
    public async Task<ActionResult<List<MedicationOrder>>> GetOverdueOrders([FromQuery] int delayDays = 7)
    {
        try
        {
            var orders = await _pharmacyManagerService.GetOverdueMedicationOrdersAsync(delayDays);
            return Ok(orders ?? new List<MedicationOrder>());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving overdue medication orders");
            return StatusCode(500, new { message = "Error retrieving overdue orders" });
        }
    }
}

public class CreateMedicationOrderRequest
{
    public int SupplierId { get; set; }
    public int? PharmacyId { get; set; }
    public List<OrderItemRequest> Items { get; set; } = new();
}

public class OrderItemRequest
{
    public int MedicationId { get; set; }
    public int QuantityOrdered { get; set; }
}

public class ReceiveMedicationOrderRequest
{
    public DateTime ReceivedDate { get; set; }
    public List<ReceiveItemRequest> Items { get; set; } = new();
}

public class ReceiveItemRequest
{
    public int MedicationId { get; set; }
    public int QuantityReceived { get; set; }
}

public class UpdateMedicationOrderStatusRequest
{
    public MedicationOrderStatus Status { get; set; }
}
