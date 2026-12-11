
using System.ComponentModel.DataAnnotations;

namespace RestaurantManagement.Core.DTOs.OrderItems
{
    public class CreateOrderItemDto
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int OrderId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int MenuItemId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
}
