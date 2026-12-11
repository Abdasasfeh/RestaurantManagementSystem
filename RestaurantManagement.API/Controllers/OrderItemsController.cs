
using Microsoft.AspNetCore.Mvc;
using RestaurantManagement.Core.DTOs.OrderItems;
using RestaurantManagement.Core.Interfaces.Services;

namespace RestaurantManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderItemsController : ControllerBase
    {
        private readonly IOrderItemService _orderItemService;

        public OrderItemsController(
            IOrderItemService orderItemService)
        {
            _orderItemService = orderItemService;
        }

        // GET: api/OrderItems
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? searchTerm = null,
            [FromQuery] string? sortBy = "id",
            [FromQuery] bool sortDescending = false)
        {
            var result = await _orderItemService.GetAllAsync(
                pageNumber,
                pageSize,
                searchTerm,
                sortBy,
                sortDescending);

            return Ok(result);
        }

        // GET: api/OrderItems/1
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _orderItemService.GetByIdAsync(id);

            if (item == null)
            {
                return NotFound(new
                {
                    message = "Order item not found."
                });
            }

            return Ok(item);
        }

        // GET: api/OrderItems/order/1
        [HttpGet("order/{orderId:int}")]
        public async Task<IActionResult> GetByOrder(int orderId)
        {
            try
            {
                var items = await _orderItemService
                    .GetByOrderAsync(orderId);

                return Ok(items);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new
                {
                    message = ex.Message
                });
            }
        }

        // POST: api/OrderItems
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateOrderItemDto dto)
        {
            try
            {
                var item = await _orderItemService.CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = item.Id },
                    item);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // PUT: api/OrderItems/1
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateOrderItemDto dto)
        {
            try
            {
                var updated = await _orderItemService.UpdateAsync(
                    id,
                    dto);

                if (!updated)
                {
                    return NotFound(new
                    {
                        message = "Order item not found."
                    });
                }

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

        // DELETE: api/OrderItems/1
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _orderItemService.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound(new
                {
                    message = "Order item not found."
                });
            }

            return NoContent();
        }
    }
}
