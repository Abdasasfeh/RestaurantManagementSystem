
using System.ComponentModel.DataAnnotations;

namespace RestaurantManagement.Core.DTOs.OrderItems
{
    public class UpdateOrderItemDto
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
}
