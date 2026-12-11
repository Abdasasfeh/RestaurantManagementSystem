
namespace RestaurantManagement.Core.DTOs.Orders
{
    public class CreateOrderItemDto
    {
        public int MenuItemId { get; set; }

        public int Quantity { get; set; }
    }
}
