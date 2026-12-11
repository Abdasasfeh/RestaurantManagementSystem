using System;
using System.Collections.Generic;
using System.Text;

namespace RestaurantManagement.Core.Entities
{
    public class RestaurantTable
    {
        public int Id { get; set; }
        public int TableNumber { get; set; }
        public int Capacity { get; set; }
        public bool IsAvailable { get; set; } = true;

        public ICollection<Reservation> Reservations { get; set; }
            = new List<Reservation>();

        public ICollection<Order> Orders { get; set; }
            = new List<Order>();
    }
}
