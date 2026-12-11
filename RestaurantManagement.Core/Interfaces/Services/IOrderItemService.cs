
using RestaurantManagement.Core.DTOs.OrderItems;

namespace RestaurantManagement.Core.Interfaces.Services
{
    public interface IOrderItemService
    {
        Task<OrderItemPagedResultDto> GetAllAsync(
            int pageNumber = 1,
            int pageSize = 10,
            string? searchTerm = null,
            string? sortBy = "id",
            bool sortDescending = false);

        Task<OrderItemDto?> GetByIdAsync(int id);

        Task<IReadOnlyList<OrderItemDto>> GetByOrderAsync(
            int orderId);

        Task<OrderItemDto> CreateAsync(
            CreateOrderItemDto dto);

        Task<bool> UpdateAsync(
            int id,
            UpdateOrderItemDto dto);

        Task<bool> DeleteAsync(int id);
    }
}
