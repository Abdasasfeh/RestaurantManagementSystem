using RestaurantManagement.Core.DTOs.Customers;
using RestaurantManagement.Core.DTOs.Common;

namespace RestaurantManagement.Core.Interfaces.Services
{
    public interface ICustomerService
    {
        Task<IEnumerable<CustomerDto>> GetAllAsync();
        Task<PagedResultDto<CustomerDto>> GetPagedAsync(
           int pageNumber,
           int pageSize,
           string? searchTerm = null,
           string? sortBy = null,
           bool sortDescending = false);
        Task<CustomerDto?> GetByIdAsync(int id);

        Task<CustomerDto> CreateAsync(CreateCustomerDto dto);

        Task<CustomerDto?> UpdateAsync(int id, UpdateCustomerDto dto);

        Task<bool> DeleteAsync(int id);
    }
}