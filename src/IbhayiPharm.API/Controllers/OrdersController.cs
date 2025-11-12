using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using IbhayiPharm.Business.Services;
using IbhayiPharm.Models.Entities;

namespace IbhayiPharm.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly ICustomerService _customerService;
    private readonly IPharmacyManagerService _pharmacyManagerService;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(
        ICustomerService customerService,
        IPharmacyManagerService pharmacyManagerService,
        ILogger<OrdersController> logger)
    {
        _customerService = customerService;
        _pharmacyManagerService = pharmacyManagerService;
        _logger = logger;
    }

    // Customer: Create new order from prescription
    [HttpPost]
    [Authorize(Roles = "Customer")]
    public async Task<ActionResult> CreateOrder([FromBody] CreateOrderRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var customerId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
            if (customerId == 0)
                return Unauthorized();

            var order = await _customerService.CreateOrderAsync(
                customerId,
                request.PrescriptionId,
                request.PharmacyId,
                request.PaymentMethod
            );

            if (order == null)
                return BadRequest(new { message = "Error creating order" });

            return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating order");
            return StatusCode(500, new { message = "Error creating order" });
        }
    }

    // Customer: Get customer orders
    [HttpGet("my-orders")]
    [Authorize(Roles = "Customer")]
    public async Task<ActionResult<List<Order>>> GetMyOrders()
    {
        try
        {
            var customerId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
            if (customerId == 0)
                return Unauthorized();

            var orders = await _customerService.GetCustomerOrdersAsync(customerId);
            return Ok(orders ?? new List<Order>());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving customer orders");
            return StatusCode(500, new { message = "Error retrieving orders" });
        }
    }

    // Any role: Get order by ID
    [HttpGet("{id}")]
    public async Task<ActionResult<Order>> GetById(int id)
    {
        try
        {
            var order = await _customerService.GetOrderByIdAsync(id);
            if (order == null)
                return NotFound(new { message = "Order not found" });

            return Ok(order);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving order");
            return StatusCode(500, new { message = "Error retrieving order" });
        }
    }

    // Manager: Get all orders
    [HttpGet]
    [Authorize(Roles = "Manager")]
    public async Task<ActionResult<List<Order>>> GetAllOrders(
        [FromQuery] OrderStatus? status = null,
        [FromQuery] int? pharmacyId = null)
    {
        try
        {
            var orders = await _pharmacyManagerService.GetOrdersAsync(status, pharmacyId);
            return Ok(orders ?? new List<Order>());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving orders");
            return StatusCode(500, new { message = "Error retrieving orders" });
        }
    }

    // Manager: Update order status
    [HttpPut("{id}/status")]
    [Authorize(Roles = "Manager")]
    public async Task<ActionResult> UpdateOrderStatus(int id, [FromBody] UpdateOrderStatusRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var success = await _pharmacyManagerService.UpdateOrderStatusAsync(id, request.Status, request.Notes);

            if (!success)
                return BadRequest(new { message = "Error updating order status" });

            return Ok(new { message = "Order status updated successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating order status");
            return StatusCode(500, new { message = "Error updating order status" });
        }
    }

    // Manager: Mark order as ready for pickup
    [HttpPost("{id}/ready-for-pickup")]
    [Authorize(Roles = "Manager")]
    public async Task<ActionResult> MarkReadyForPickup(int id)
    {
        try
        {
            var success = await _pharmacyManagerService.UpdateOrderStatusAsync(
                id,
                OrderStatus.ReadyForPickup,
                "Order is ready for customer pickup"
            );

            if (!success)
                return BadRequest(new { message = "Error marking order ready" });

            return Ok(new { message = "Order marked as ready for pickup" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error marking order ready");
            return StatusCode(500, new { message = "Error marking order ready" });
        }
    }

    // Manager: Mark order as delivered
    [HttpPost("{id}/deliver")]
    [Authorize(Roles = "Manager")]
    public async Task<ActionResult> DeliverOrder(int id)
    {
        try
        {
            var success = await _pharmacyManagerService.UpdateOrderStatusAsync(
                id,
                OrderStatus.Delivered,
                "Order delivered to customer"
            );

            if (!success)
                return BadRequest(new { message = "Error delivering order" });

            return Ok(new { message = "Order marked as delivered" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error delivering order");
            return StatusCode(500, new { message = "Error delivering order" });
        }
    }

    // Customer: Cancel order
    [HttpPost("{id}/cancel")]
    [Authorize(Roles = "Customer")]
    public async Task<ActionResult> CancelOrder(int id)
    {
        try
        {
            var customerId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
            if (customerId == 0)
                return Unauthorized();

            // Verify order belongs to customer
            var order = await _customerService.GetOrderByIdAsync(id);
            if (order?.CustomerId != customerId)
                return Forbidden(new { message = "Cannot cancel someone else's order" });

            var success = await _customerService.CancelOrderAsync(id);

            if (!success)
                return BadRequest(new { message = "Error canceling order" });

            return Ok(new { message = "Order cancelled successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error canceling order");
            return StatusCode(500, new { message = "Error canceling order" });
        }
    }

    // Customer: Request repeat order
    [HttpPost("{id}/request-repeat")]
    [Authorize(Roles = "Customer")]
    public async Task<ActionResult> RequestRepeatOrder(int id)
    {
        try
        {
            var customerId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "0");
            if (customerId == 0)
                return Unauthorized();

            var success = await _customerService.RequestRepeatOrderAsync(customerId, id);

            if (!success)
                return BadRequest(new { message = "Error requesting repeat order" });

            return Ok(new { message = "Repeat order requested successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error requesting repeat order");
            return StatusCode(500, new { message = "Error requesting repeat order" });
        }
    }

    // Manager: Get order items
    [HttpGet("{id}/items")]
    [Authorize(Roles = "Manager")]
    public async Task<ActionResult<List<OrderItem>>> GetOrderItems(int id)
    {
        try
        {
            var items = await _pharmacyManagerService.GetOrderItemsAsync(id);
            if (items == null)
                return NotFound(new { message = "Order not found" });

            return Ok(items);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving order items");
            return StatusCode(500, new { message = "Error retrieving order items" });
        }
    }

    // Manager: Get order statistics
    [HttpGet("statistics/summary")]
    [Authorize(Roles = "Manager")]
    public async Task<ActionResult> GetOrderStatistics()
    {
        try
        {
            var pending = await _pharmacyManagerService.GetOrdersAsync(OrderStatus.Pending, null);
            var ready = await _pharmacyManagerService.GetOrdersAsync(OrderStatus.ReadyForPickup, null);
            var delivered = await _pharmacyManagerService.GetOrdersAsync(OrderStatus.Delivered, null);

            return Ok(new
            {
                totalOrders = (pending?.Count ?? 0) + (ready?.Count ?? 0) + (delivered?.Count ?? 0),
                pending = pending?.Count ?? 0,
                readyForPickup = ready?.Count ?? 0,
                delivered = delivered?.Count ?? 0
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving order statistics");
            return StatusCode(500, new { message = "Error retrieving statistics" });
        }
    }
}

public class CreateOrderRequest
{
    public int PrescriptionId { get; set; }
    public int PharmacyId { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
}

public class UpdateOrderStatusRequest
{
    public OrderStatus Status { get; set; }
    public string? Notes { get; set; }
}
