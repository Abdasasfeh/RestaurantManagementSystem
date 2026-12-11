namespace RestaurantManagement.Core.DTOs.MenuItems
{
    public class UpdateMenuItemDto
    {
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public bool IsAvailable { get; set; }

        public int CategoryId { get; set; }
    }
}
