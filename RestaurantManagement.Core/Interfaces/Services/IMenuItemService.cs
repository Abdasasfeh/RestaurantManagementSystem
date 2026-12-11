using RestaurantManagement.Core.DTOs.MenuItems;

namespace RestaurantManagement.Core.Interfaces.Services
{
    public interface IMenuItemService
    {
        Task<IEnumerable<MenuItemDto>> GetAllAsync();

        Task<MenuItemDto?> GetByIdAsync(int id);

        Task<MenuItemDto> CreateAsync(CreateMenuItemDto dto);

        Task<MenuItemDto?> UpdateAsync(int id, UpdateMenuItemDto dto);

        Task<bool> DeleteAsync(int id);
    }
}