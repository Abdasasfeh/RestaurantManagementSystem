
using Microsoft.AspNetCore.Mvc;
using RestaurantManagement.Core.DTOs.Categories;
using RestaurantManagement.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;

namespace RestaurantManagement.API.Controllers
{
    [Authorize]

    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        // GET: api/Categories
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryDto>>> GetAll()
        {
            var categories = await _categoryService.GetAllAsync();

            return Ok(categories);
        }

        // GET: api/Categories/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CategoryDto>> GetById(int id)
        {
            var category = await _categoryService.GetByIdAsync(id);

            if (category == null)
                return NotFound();

            return Ok(category);
        }

        // GET: api/Categories/active
        [HttpGet("active")]
        public async Task<ActionResult<IEnumerable<CategoryDto>>> GetActive()
        {
            var categories = await _categoryService.GetActiveCategoriesAsync();

            return Ok(categories);
        }

        // POST: api/Categories
        [Authorize(Roles = "Admin")]

        [HttpPost]
        public async Task<ActionResult<CategoryDto>> Create(
            CreateCategoryDto dto)
        {
            var category = await _categoryService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = category.Id },
                category
            );
        }

        // PUT: api/Categories/5
        [Authorize(Roles = "Admin")]

        [HttpPut("{id}")]
        public async Task<ActionResult<CategoryDto>> Update(
         int id,
   
         UpdateCategoryDto dto)
        {
            var updated = await _categoryService.UpdateAsync(id, dto);

            if (!updated)
                return NotFound();

            return NoContent();
          
        }

        // DELETE: api/Categories/5
        [Authorize(Roles = "Admin")]

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _categoryService.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
