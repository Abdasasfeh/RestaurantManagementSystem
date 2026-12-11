
namespace RestaurantManagement.Core.DTOs.Reservations
{
    public class ReservationDto
    {
        public int Id { get; set; }

        public DateTime ReservationDate { get; set; }

        public int NumberOfGuests { get; set; }

        public string Status { get; set; } = "Pending";

        public int CustomerId { get; set; }

        public int RestaurantTableId { get; set; }
    }
}
