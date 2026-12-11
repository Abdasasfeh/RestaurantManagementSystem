using RestaurantManagement.Core.DTOs.MenuItems;
using RestaurantManagement.Core.Entities;
using RestaurantManagement.Core.Interfaces;
using RestaurantManagement.Core.Interfaces.Services;

namespace RestaurantManagement.Infrastructure.Services
{
    public class MenuItemService : IMenuItemService
    {
        private readonly IUnitOfWork _unitOfWork;

        public MenuItemService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<MenuItemDto>> GetAllAsync()
        {
            var menuItems = await _unitOfWork.MenuItems.GetAllAsync();

            return menuItems.Select(MapToDto).ToList();
        }

        public async Task<MenuItemDto?> GetByIdAsync(int id)
        {
            var menuItem = await _unitOfWork.MenuItems.GetByIdAsync(id);

            if (menuItem == null)
                return null;

            return MapToDto(menuItem);
        }

        public async Task<MenuItemDto> CreateAsync(
            CreateMenuItemDto dto)
        {
            var menuItem = new MenuItem
            {
                Name = dto.Name.Trim(),
                Description = dto.Description,
                Price = dto.Price,
                IsAvailable = dto.IsAvailable,
                CategoryId = dto.CategoryId
            };

            await _unitOfWork.MenuItems.AddAsync(menuItem);

            await _unitOfWork.SaveChangesAsync();

            return MapToDto(menuItem);
        }

        public async Task<MenuItemDto?> UpdateAsync(
            int id,
            UpdateMenuItemDto dto)
        {
            var menuItem = await _unitOfWork.MenuItems.GetByIdAsync(id);

            if (menuItem == null)
                return null;

            menuItem.Name = dto.Name.Trim();
            menuItem.Description = dto.Description;
            menuItem.Price = dto.Price;
            menuItem.IsAvailable = dto.IsAvailable;
            menuItem.CategoryId = dto.CategoryId;

            _unitOfWork.MenuItems.Update(menuItem);

            await _unitOfWork.SaveChangesAsync();

            return MapToDto(menuItem);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var menuItem = await _unitOfWork.MenuItems.GetByIdAsync(id);

            if (menuItem == null)
                return false;

            _unitOfWork.MenuItems.Delete(menuItem);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        private static MenuItemDto MapToDto(MenuItem menuItem)
        {
            return new MenuItemDto
            {
                Id = menuItem.Id,
                Name = menuItem.Name,
                Description = menuItem.Description,
                Price = menuItem.Price,
                IsAvailable = menuItem.IsAvailable,
                CategoryId = menuItem.CategoryId
            };
        }
    }
}