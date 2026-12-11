
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantManagement.Core.DTOs.Inventory;
using RestaurantManagement.Core.Interfaces.Services;

namespace RestaurantManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class InventoriesController : ControllerBase
    {
        private readonly IInventoryService _inventoryService;

        public InventoriesController(IInventoryService inventoryService)
        {
            _inventoryService = inventoryService;
        }

        // GET: api/Inventories
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var inventories = await _inventoryService.GetAllAsync();

            return Ok(inventories);
        }

        // GET: api/Inventories/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
                return BadRequest(new { message = "Invalid inventory ID." });

            var inventory = await _inventoryService.GetByIdAsync(id);

            if (inventory == null)
                return NotFound(new { message = "Inventory item not found." });

            return Ok(inventory);
        }

        // GET: api/Inventories/paged
        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? searchTerm = null,
            [FromQuery] bool lowStockOnly = false,
            [FromQuery] string? sortBy = "name",
            [FromQuery] bool sortDescending = false)
        {
            if (pageNumber < 1)
                return BadRequest(new
                {
                    message = "Page number must be greater than zero."
                });

            if (pageSize < 1 || pageSize > 100)
                return BadRequest(new
                {
                    message = "Page size must be between 1 and 100."
                });

            var result = await _inventoryService.GetPagedAsync(
                pageNumber,
                pageSize,
                searchTerm,
                lowStockOnly,
                sortBy,
                sortDescending);

            return Ok(new
            {
                items = result.Items,
                pageNumber,
                pageSize,
                totalCount = result.TotalCount,
                totalPages = (int)Math.Ceiling(
                    result.TotalCount / (double)pageSize)
            });
        }

        // POST: api/Inventories
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateInventoryDto dto)
        {
            var inventory = await _inventoryService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = inventory.Id },
                inventory);
        }

        // PUT: api/Inventories/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateInventoryDto dto)
        {
            if (id <= 0)
                return BadRequest(new { message = "Invalid inventory ID." });

            var inventory = await _inventoryService.UpdateAsync(id, dto);

            if (inventory == null)
                return NotFound(new { message = "Inventory item not found." });

            return Ok(inventory);
        }

        // DELETE: api/Inventories/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest(new { message = "Invalid inventory ID." });

            var deleted = await _inventoryService.DeleteAsync(id);

            if (!deleted)
                return NotFound(new { message = "Inventory item not found." });

            return NoContent();
        }
    }
}
