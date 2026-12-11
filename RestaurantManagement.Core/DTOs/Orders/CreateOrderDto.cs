
namespace RestaurantManagement.Core.DTOs.Orders
{
    public class CreateOrderDto
    {
        public int? CustomerId { get; set; }

        public int? RestaurantTableId { get; set; }

        public List<CreateOrderItemDto> Items { get; set; } = new();
    }
}
