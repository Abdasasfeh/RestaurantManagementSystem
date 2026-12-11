
namespace RestaurantManagement.Core.DTOs.Reservations
{
    public class UpdateReservationDto
    {
        public DateTime ReservationDate { get; set; }

        public int NumberOfGuests { get; set; }

        public string Status { get; set; } = "Pending";

        public int CustomerId { get; set; }

        public int RestaurantTableId { get; set; }
    }
}
