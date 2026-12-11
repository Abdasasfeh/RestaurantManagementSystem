using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantManagement.Core.DTOs.Orders;
using RestaurantManagement.Core.Interfaces.Services;

namespace RestaurantManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        private bool TryGetUserId(out int userId)
        {
            return int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out userId);
        }

        // GET: api/Orders
        [HttpGet]
        [Authorize(Roles = "Admin,Employee")]
        public async Task<IActionResult> GetAll()
        {
            var orders = await _orderService.GetAllAsync();

            return Ok(orders);
        }

        // GET: api/Orders/1
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var order = await _orderService.GetByIdAsync(id);

            if (order == null)
                return NotFound(new
                {
                    message = "Order not found."
                });

            // Customer can only access their own orders
            if (User.IsInRole("Customer"))
            {
                if (!TryGetUserId(out int userId))
                    return Forbid();

                var isOwner =
                    await _orderService.IsOrderOwnedByUserAsync(
                        id, userId);

                if (!isOwner)
                    return Forbid();
            }

            return Ok(order);
        }

        // GET: api/Orders/customer/1
        [HttpGet("customer/{customerId:int}")]
        public async Task<IActionResult> GetByCustomer(int customerId)
        {
            if (User.IsInRole("Customer"))
            {
                if (!TryGetUserId(out int userId))
                    return Forbid();

                var ownCustomerId =
                    await _orderService.GetCustomerIdByUserIdAsync(userId);

                if (!ownCustomerId.HasValue ||
                    ownCustomerId.Value != customerId)
                {
                    return Forbid();
                }
            }

            var orders =
                await _orderService.GetByCustomerAsync(customerId);

            return Ok(orders);
        }

        // POST: api/Orders
        [HttpPost]
        [Authorize(Roles = "Admin,Employee,Customer")]
        public async Task<IActionResult> Create(
            [FromBody] CreateOrderDto dto)
        {
            try
            {
                // Customer must use their own CustomerId
                if (User.IsInRole("Customer"))
                {
                    if (!TryGetUserId(out int userId))
                        return Forbid();

                    var customerId =
                        await _orderService.GetCustomerIdByUserIdAsync(
                            userId);

                    if (!customerId.HasValue)
                        return Forbid();

                    // Ignore any CustomerId sent by the customer
                    dto.CustomerId = customerId.Value;
                }

                var order = await _orderService.CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = order.Id },
                    order);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // Update complete order
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Employee")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateOrderDto dto)
        {
            try
            {
                var updatedOrder = await _orderService.UpdateAsync(id, dto);

                if (updatedOrder == null)
                    return NotFound(new
                    {
                        message = "Order not found."
                    });

                return Ok(updatedOrder);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }


        // PUT: api/Orders/1/status
        [HttpPut("{id:int}/status")]
        [Authorize(Roles = "Admin,Employee")]
        public async Task<IActionResult> UpdateStatus(
            int id,
            [FromQuery] string status)
        {
            try
            {
                var updated =
                    await _orderService.UpdateStatusAsync(id, status);

                if (!updated)
                    return NotFound(new
                    {
                        message = "Order not found."
                    });

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // DELETE: api/Orders/1
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _orderService.DeleteAsync(id);

            if (!deleted)
                return NotFound(new
                {
                    message = "Order not found."
                });

            return NoContent();
        }
    }
}
