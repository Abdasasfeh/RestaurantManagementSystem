
namespace RestaurantManagement.Core.DTOs.OrderItems
{
    public class OrderItemPagedResultDto
    {
        public IReadOnlyList<OrderItemDto> Items { get; set; }
            = new List<OrderItemDto>();

        public int PageNumber { get; set; }

        public int PageSize { get; set; }

        public int TotalCount { get; set; }

        public int TotalPages { get; set; }
    }
}
