using RestaurantManagement.Core.DTOs.Payments;
using RestaurantManagement.Core.DTOs.Common;

namespace RestaurantManagement.Core.Interfaces.Services
{
    public interface IPaymentService
    {
        Task<PagedResultDto<PaymentDto>> GetPagedAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null,
            string? sortBy = null,
            bool sortDescending = false,
            string? status = null,
            int? orderId = null);

        Task<PaymentDto?> GetByIdAsync(int id);

        Task<IEnumerable<PaymentDto>> GetByOrderIdAsync(int orderId);

        Task<PaymentDto> CreateAsync(CreatePaymentDto dto);

        Task<PaymentDto?> UpdateAsync(int id, UpdatePaymentDto dto);

        Task<bool> DeleteAsync(int id);
    }
}