
namespace RestaurantManagement.Core.DTOs.RestaurantTables
{
    public class UpdateRestaurantTableDto
    {
        public int TableNumber { get; set; }
        public int Capacity { get; set; }
        public bool IsAvailable { get; set; }
    }
}
