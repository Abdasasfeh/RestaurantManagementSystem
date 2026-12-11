
namespace RestaurantManagement.Core.DTOs.Reservations
{
    public class CreateReservationDto
    {
        public DateTime ReservationDate { get; set; }

        public int NumberOfGuests { get; set; }

        public int CustomerId { get; set; }

        public int RestaurantTableId { get; set; }
    }
}
