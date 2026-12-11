
using RestaurantManagement.Core.DTOs.Common;
using RestaurantManagement.Core.DTOs.Payments;
using RestaurantManagement.Core.Entities;
using RestaurantManagement.Core.Interfaces;
using RestaurantManagement.Core.Interfaces.Services;

namespace RestaurantManagement.Infrastructure.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PaymentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // Pagination, Searching, Filtering and Sorting
        public async Task<PagedResultDto<PaymentDto>> GetPagedAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null,
            string? sortBy = null,
            bool sortDescending = false,
            string? status = null,
            int? orderId = null)
        {
            pageNumber = Math.Max(pageNumber, 1);
            pageSize = Math.Clamp(pageSize, 1, 100);

            searchTerm = searchTerm?.Trim();
            status = status?.Trim();

            // Searching and Filtering
            System.Linq.Expressions.Expression<Func<Payment, bool>> predicate =
                p =>
                    (string.IsNullOrWhiteSpace(searchTerm) ||
                     p.PaymentMethod.Contains(searchTerm) ||
                     p.Status.Contains(searchTerm)) &&

                    (string.IsNullOrWhiteSpace(status) ||
                     p.Status == status) &&

                    (!orderId.HasValue ||
                     p.OrderId == orderId.Value);

            // Sorting
            Func<IQueryable<Payment>,
                IOrderedQueryable<Payment>> orderBy;

            if (string.Equals(sortBy, "Amount",
                StringComparison.OrdinalIgnoreCase))
            {
                orderBy = sortDescending
                    ? query => query.OrderByDescending(p => p.Amount)
                    : query => query.OrderBy(p => p.Amount);
            }
            else if (string.Equals(sortBy, "PaymentDate",
                StringComparison.OrdinalIgnoreCase))
            {
                orderBy = sortDescending
                    ? query => query.OrderByDescending(p => p.PaymentDate)
                    : query => query.OrderBy(p => p.PaymentDate);
            }
            else if (string.Equals(sortBy, "Status",
                StringComparison.OrdinalIgnoreCase))
            {
                orderBy = sortDescending
                    ? query => query.OrderByDescending(p => p.Status)
                    : query => query.OrderBy(p => p.Status);
            }
            else if (string.Equals(sortBy, "PaymentMethod",
                StringComparison.OrdinalIgnoreCase))
            {
                orderBy = sortDescending
                    ? query => query.OrderByDescending(p => p.PaymentMethod)
                    : query => query.OrderBy(p => p.PaymentMethod);
            }
            else
            {
                orderBy = sortDescending
                    ? query => query.OrderByDescending(p => p.Id)
                    : query => query.OrderBy(p => p.Id);
            }

            var result = await _unitOfWork.Payments.GetPagedAsync(
                pageNumber,
                pageSize,
                predicate,
                orderBy);

            return new PagedResultDto<PaymentDto>
            {
                Items = result.Items.Select(MapToDto).ToList(),
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = result.TotalCount
            };
        }

        // Get payment by ID
        public async Task<PaymentDto?> GetByIdAsync(int id)
        {
            var payment = await _unitOfWork.Payments.GetByIdAsync(id);

            if (payment == null)
                return null;

            return MapToDto(payment);
        }

        // Get payments by Order ID
        public async Task<IEnumerable<PaymentDto>> GetByOrderIdAsync(
            int orderId)
        {
            var payments = await _unitOfWork.Payments.FindAsync(
                p => p.OrderId == orderId);

            return payments.Select(MapToDto).ToList();
        }

        // Create payment
        public async Task<PaymentDto> CreateAsync(CreatePaymentDto dto)
        {
            if (dto.Amount <= 0)
                throw new ArgumentException(
                    "Payment amount must be greater than zero.");

            if (string.IsNullOrWhiteSpace(dto.PaymentMethod))
                throw new ArgumentException(
                    "Payment method is required.");

            var order = await _unitOfWork.Orders.GetByIdAsync(dto.OrderId);

            if (order == null)
                throw new ArgumentException(
                    "Order does not exist.");

            var payment = new Payment
            {
                Amount = dto.Amount,
                PaymentDate = DateTime.UtcNow,
                PaymentMethod = dto.PaymentMethod.Trim(),
                Status = "Pending",
                OrderId = dto.OrderId
            };

            await _unitOfWork.Payments.AddAsync(payment);

            await _unitOfWork.SaveChangesAsync();

            return MapToDto(payment);
        }

        // Update payment
        public async Task<PaymentDto?> UpdateAsync(
            int id,
            UpdatePaymentDto dto)
        {
            var payment = await _unitOfWork.Payments.GetByIdAsync(id);

            if (payment == null)
                return null;

            if (dto.Amount <= 0)
                throw new ArgumentException(
                    "Payment amount must be greater than zero.");

            if (string.IsNullOrWhiteSpace(dto.PaymentMethod))
                throw new ArgumentException(
                    "Payment method is required.");

            var allowedStatuses = new[]
            {
                "Pending",
                "Completed",
                "Failed",
                "Refunded"
            };

            if (!allowedStatuses.Contains(dto.Status))
                throw new ArgumentException(
                    "Invalid payment status.");

            payment.Amount = dto.Amount;
            payment.PaymentMethod = dto.PaymentMethod.Trim();
            payment.Status = dto.Status;

            _unitOfWork.Payments.Update(payment);

            await _unitOfWork.SaveChangesAsync();

            return MapToDto(payment);
        }

        // Delete payment
        public async Task<bool> DeleteAsync(int id)
        {
            var payment = await _unitOfWork.Payments.GetByIdAsync(id);

            if (payment == null)
                return false;

            _unitOfWork.Payments.Delete(payment);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        // Map Entity to DTO
        private static PaymentDto MapToDto(Payment payment)
        {
            return new PaymentDto
            {
                Id = payment.Id,
                Amount = payment.Amount,
                PaymentDate = payment.PaymentDate,
                PaymentMethod = payment.PaymentMethod,
                Status = payment.Status,
                OrderId = payment.OrderId
            };
        }
    }
}
