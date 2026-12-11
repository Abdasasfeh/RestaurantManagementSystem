

using System.Collections.Generic;

namespace RestaurantManagement.Core.Entities
{
    public class Customer
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string? Email { get; set; }

        // Optional One-to-One relationship
        public int? UserId { get; set; }

        public User? User { get; set; }

        public ICollection<Reservation> Reservations { get; set; }
            = new List<Reservation>();

        public ICollection<Order> Orders { get; set; }
            = new List<Order>();
    }
}
