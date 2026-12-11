
namespace RestaurantManagement.Core.DTOs.Orders
{
    public class OrderDto
    {
        public int Id { get; set; }

        public DateTime OrderDate { get; set; }

        public string Status { get; set; } = string.Empty;

        public decimal TotalAmount { get; set; }

        public int? CustomerId { get; set; }

        public int? RestaurantTableId { get; set; }

        public List<OrderItemDto> Items { get; set; } = new();
    }
}
