
using RestaurantManagement.Core.DTOs.Orders;

namespace RestaurantManagement.Core.Interfaces.Services
{
    public interface IOrderService
    {
        Task<IEnumerable<OrderDto>> GetAllAsync();

        Task<OrderDto?> GetByIdAsync(int id);

        Task<IEnumerable<OrderDto>> GetByCustomerAsync(int customerId);

        Task<OrderDto> CreateAsync(CreateOrderDto dto);
        Task<OrderDto?> UpdateAsync(int id, UpdateOrderDto dto);

        Task<bool> UpdateStatusAsync(int id, string status);

        Task<bool> DeleteAsync(int id);
        Task<int?> GetCustomerIdByUserIdAsync(int userId);

        Task<bool> IsOrderOwnedByUserAsync(int orderId, int userId);
    }
}
