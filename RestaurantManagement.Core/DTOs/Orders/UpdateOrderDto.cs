
namespace RestaurantManagement.Core.DTOs.Orders
{
    public class UpdateOrderDto
    {
        public int? CustomerId { get; set; }

        public int? RestaurantTableId { get; set; }

        public List<CreateOrderItemDto> Items { get; set; } = new();
    }
}
