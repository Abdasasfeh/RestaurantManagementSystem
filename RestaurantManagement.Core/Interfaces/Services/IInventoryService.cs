
using RestaurantManagement.Core.DTOs.Inventory;

namespace RestaurantManagement.Core.Interfaces.Services
{
    public interface IInventoryService
    {
        Task<IEnumerable<InventoryResponseDto>> GetAllAsync();

        Task<InventoryResponseDto?> GetByIdAsync(int id);

        Task<InventoryResponseDto> CreateAsync(
            CreateInventoryDto dto);

        Task<InventoryResponseDto?> UpdateAsync(
            int id,
            UpdateInventoryDto dto);

        Task<bool> DeleteAsync(int id);

        Task<(IEnumerable<InventoryResponseDto> Items, int TotalCount)>
            GetPagedAsync(
                int pageNumber,
                int pageSize,
                string? searchTerm,
                bool lowStockOnly,
                string? sortBy,
                bool sortDescending);
    }
}
