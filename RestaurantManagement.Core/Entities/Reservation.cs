using System;
using System.Collections.Generic;
using System.Text;

namespace RestaurantManagement.Core.Entities
{
    public class Reservation
    {
        public int Id { get; set; }
        public DateTime ReservationDate { get; set; }
        public int NumberOfGuests { get; set; }
        public string Status { get; set; } = "Pending";

        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;

        public int RestaurantTableId { get; set; }
        public RestaurantTable RestaurantTable { get; set; } = null!;
    }
}
