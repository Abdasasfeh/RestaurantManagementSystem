namespace RestaurantManagement.Core.DTOs.Inventory
{
    public class InventoryResponseDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public decimal Quantity { get; set; }

        public string Unit { get; set; } = string.Empty;

        public decimal MinimumQuantity { get; set; }

        public DateTime LastUpdated { get; set; }
    }
}