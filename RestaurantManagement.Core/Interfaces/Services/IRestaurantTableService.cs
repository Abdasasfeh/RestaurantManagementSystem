
using RestaurantManagement.Core.DTOs.RestaurantTables;

namespace RestaurantManagement.Core.Interfaces.Services
{
    public interface IRestaurantTableService
    {
        Task<IReadOnlyList<RestaurantTableDto>> GetAllAsync();

        Task<RestaurantTableDto?> GetByIdAsync(int id);

        Task<IReadOnlyList<RestaurantTableDto>> GetAvailableAsync();

        Task<RestaurantTableDto> CreateAsync(
            CreateRestaurantTableDto dto);

        Task<bool> UpdateAsync(
            int id,
            UpdateRestaurantTableDto dto);

        Task<bool> DeleteAsync(int id);
    }
}
