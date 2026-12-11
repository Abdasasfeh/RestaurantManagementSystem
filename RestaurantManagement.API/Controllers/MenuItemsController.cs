//using Microsoft.AspNetCore.Mvc;
//using RestaurantManagement.Core.DTOs.MenuItems;
//using RestaurantManagement.Core.Interfaces.Services;
//using Microsoft.AspNetCore.Authorization;
//namespace RestaurantManagement.API.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class MenuItemsController : ControllerBase
//    {
//        private readonly IMenuItemService _menuItemService;

//        public MenuItemsController(IMenuItemService menuItemService)
//        {
//            _menuItemService = menuItemService;
//        }

//        [HttpGet]
//        public async Task<IActionResult> GetAll()
//        {
//            var menuItems = await _menuItemService.GetAllAsync();

//            return Ok(menuItems);
//        }

//        [HttpGet("{id}")]
//        public async Task<IActionResult> GetById(int id)
//        {
//            var menuItem = await _menuItemService.GetByIdAsync(id);

//            if (menuItem == null)
//                return NotFound();

//            return Ok(menuItem);
//        }

//        [HttpPost]
//        public async Task<IActionResult> Create(CreateMenuItemDto dto)
//        {
//            var menuItem = await _menuItemService.CreateAsync(dto);

//            return CreatedAtAction(
//                nameof(GetById),
//                new { id = menuItem.Id },
//                menuItem);
//        }

//        [HttpPut("{id}")]
//        public async Task<IActionResult> Update(
//            int id,
//            UpdateMenuItemDto dto)
//        {
//            var updated = await _menuItemService.UpdateAsync(id, dto);

//            if (updated == null)
//                return NotFound();

//            return Ok(updated);
//        }

//        [HttpDelete("{id}")]
//        public async Task<IActionResult> Delete(int id)
//        {
//            var deleted = await _menuItemService.DeleteAsync(id);

//            if (!deleted)
//                return NotFound();

//            return NoContent();
//        }
//    }
//}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using RestaurantManagement.Core.DTOs.MenuItems;
using RestaurantManagement.Core.Interfaces.Services;

namespace RestaurantManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MenuItemsController : ControllerBase
    {
        private readonly IMenuItemService _menuItemService;

        public MenuItemsController(IMenuItemService menuItemService)
        {
            _menuItemService = menuItemService;
        }

        // GET: api/MenuItems
        // Accessible to all authenticated users
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var menuItems = await _menuItemService.GetAllAsync();

            return Ok(menuItems);
        }

        // GET: api/MenuItems/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var menuItem = await _menuItemService.GetByIdAsync(id);

            if (menuItem == null)
                return NotFound();

            return Ok(menuItem);
        }

        // POST: api/MenuItems
        // Admin only
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(CreateMenuItemDto dto)
        {
            var menuItem = await _menuItemService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = menuItem.Id },
                menuItem);
        }

        // PUT: api/MenuItems/1
        // Admin only
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(
            int id,
            UpdateMenuItemDto dto)
        {
            var updated = await _menuItemService.UpdateAsync(id, dto);

            if (updated == null)
                return NotFound();

            return Ok(updated);
        }

        // DELETE: api/MenuItems/1
        // Admin only
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _menuItemService.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
