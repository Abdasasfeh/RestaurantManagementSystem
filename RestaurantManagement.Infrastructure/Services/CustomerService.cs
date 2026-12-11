using RestaurantManagement.Core.DTOs.Customers;
using RestaurantManagement.Core.DTOs.Common;
using RestaurantManagement.Core.Entities;
using RestaurantManagement.Core.Interfaces;
using RestaurantManagement.Core.Interfaces.Services;

namespace RestaurantManagement.Infrastructure.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CustomerService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<CustomerDto>> GetAllAsync()
        {
            var customers = await _unitOfWork.Customers.GetAllAsync();

            return customers.Select(MapToDto).ToList();
        }

        public async Task<CustomerDto?> GetByIdAsync(int id)
        {
            var customer = await _unitOfWork.Customers.GetByIdAsync(id);

            if (customer == null)
                return null;

            return MapToDto(customer);
        }

        // Pagination, Searching, Filtering and Sorting
        public async Task<PagedResultDto<CustomerDto>> GetPagedAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null,
            string? sortBy = null,
            bool sortDescending = false)
        {
            // Limit page size
            pageSize = Math.Clamp(pageSize, 1, 100);

            // Searching and Filtering
            System.Linq.Expressions.Expression<Func<Customer, bool>>?
                predicate = null;

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim();

                predicate = c =>
                    c.FullName.Contains(searchTerm) ||
                    c.PhoneNumber.Contains(searchTerm) ||
                    (c.Email != null && c.Email.Contains(searchTerm));
            }

            // Sorting
            Func<IQueryable<Customer>,
                IOrderedQueryable<Customer>> orderBy;

            if (string.Equals(sortBy, "FullName",
                StringComparison.OrdinalIgnoreCase))
            {
                orderBy = sortDescending
                    ? query => query.OrderByDescending(c => c.FullName)
                    : query => query.OrderBy(c => c.FullName);
            }
            else if (string.Equals(sortBy, "Email",
                StringComparison.OrdinalIgnoreCase))
            {
                orderBy = sortDescending
                    ? query => query.OrderByDescending(c => c.Email)
                    : query => query.OrderBy(c => c.Email);
            }
            else
            {
                orderBy = sortDescending
                    ? query => query.OrderByDescending(c => c.Id)
                    : query => query.OrderBy(c => c.Id);
            }

            // Get paginated data
            var result = await _unitOfWork.Customers.GetPagedAsync(
                pageNumber,
                pageSize,
                predicate,
                orderBy);

            return new PagedResultDto<CustomerDto>
            {
                Items = result.Items.Select(MapToDto).ToList(),
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = result.TotalCount
            };
        }

        public async Task<CustomerDto> CreateAsync(
            CreateCustomerDto dto)
        {
            var customer = new Customer
            {
                FullName = dto.FullName.Trim(),
                PhoneNumber = dto.PhoneNumber.Trim(),
                Email = dto.Email?.Trim()
            };

            await _unitOfWork.Customers.AddAsync(customer);

            await _unitOfWork.SaveChangesAsync();

            return MapToDto(customer);
        }

        public async Task<CustomerDto?> UpdateAsync(
            int id,
            UpdateCustomerDto dto)
        {
            var customer = await _unitOfWork.Customers.GetByIdAsync(id);

            if (customer == null)
                return null;

            customer.FullName = dto.FullName.Trim();
            customer.PhoneNumber = dto.PhoneNumber.Trim();
            customer.Email = dto.Email?.Trim();

            _unitOfWork.Customers.Update(customer);

            await _unitOfWork.SaveChangesAsync();

            return MapToDto(customer);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var customer = await _unitOfWork.Customers.GetByIdAsync(id);

            if (customer == null)
                return false;

            _unitOfWork.Customers.Delete(customer);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        private static CustomerDto MapToDto(Customer customer)
        {
            return new CustomerDto
            {
                Id = customer.Id,
                FullName = customer.FullName,
                PhoneNumber = customer.PhoneNumber,
                Email = customer.Email
            };
        }
    }
}
