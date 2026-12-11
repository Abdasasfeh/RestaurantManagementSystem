
namespace RestaurantManagement.Core.Entities
{
    public class Inventory
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public decimal Quantity { get; set; }

        public string Unit { get; set; } = string.Empty;

        public decimal MinimumQuantity { get; set; }

        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    }
}
