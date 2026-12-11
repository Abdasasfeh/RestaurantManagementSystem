
namespace RestaurantManagement.Core.DTOs.RestaurantTables
{
    public class RestaurantTableDto
    {
        public int Id { get; set; }
        public int TableNumber { get; set; }
        public int Capacity { get; set; }
        public bool IsAvailable { get; set; }
    }
}
