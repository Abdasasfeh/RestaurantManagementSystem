using System.ComponentModel.DataAnnotations;

namespace RestaurantManagement.Core.DTOs.Inventory
{
    public class UpdateInventoryDto
    {
        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Range(typeof(decimal), "0", "9999999999999999.99")]
        public decimal Quantity { get; set; }

        [Required]
        [StringLength(30)]
        public string Unit { get; set; } = string.Empty;

        [Range(typeof(decimal), "0", "9999999999999999.99")]
        public decimal MinimumQuantity { get; set; }
    }
}