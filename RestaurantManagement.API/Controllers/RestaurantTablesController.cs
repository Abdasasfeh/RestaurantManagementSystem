
using Microsoft.AspNetCore.Mvc;
using RestaurantManagement.Core.DTOs.RestaurantTables;
using RestaurantManagement.Core.Interfaces.Services;

namespace RestaurantManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RestaurantTablesController : ControllerBase
    {
        private readonly IRestaurantTableService _restaurantTableService;

        public RestaurantTablesController(
            IRestaurantTableService restaurantTableService)
        {
            _restaurantTableService = restaurantTableService;
        }

        // GET: api/RestaurantTables
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RestaurantTableDto>>> GetAll()
        {
            var tables = await _restaurantTableService.GetAllAsync();

            return Ok(tables);
        }

        // GET: api/RestaurantTables/available
        [HttpGet("available")]
        public async Task<ActionResult<IEnumerable<RestaurantTableDto>>> GetAvailable()
        {
            var tables = await _restaurantTableService.GetAvailableAsync();

            return Ok(tables);
        }

        // GET: api/RestaurantTables/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<RestaurantTableDto>> GetById(int id)
        {
            var table = await _restaurantTableService.GetByIdAsync(id);

            if (table == null)
                return NotFound();

            return Ok(table);
        }

        // POST: api/RestaurantTables
        [HttpPost]
        public async Task<ActionResult<RestaurantTableDto>> Create(
            CreateRestaurantTableDto dto)
        {
            var table = await _restaurantTableService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = table.Id },
                table
            );
        }

        // PUT: api/RestaurantTables/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            UpdateRestaurantTableDto dto)
        {
            var updated = await _restaurantTableService.UpdateAsync(id, dto);

            if (!updated)
                return NotFound();

            return NoContent();
        }

        // DELETE: api/RestaurantTables/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _restaurantTableService.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
