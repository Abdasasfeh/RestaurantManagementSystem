using System;
using System.Collections.Generic;
using System.Text;

namespace RestaurantManagement.Core.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public string Status { get; set; } = "Pending";
        public decimal TotalAmount { get; set; }

        public int? CustomerId { get; set; }
        public Customer? Customer { get; set; }

        public int? RestaurantTableId { get; set; }
        public RestaurantTable? RestaurantTable { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; }
            = new List<OrderItem>();

        public ICollection<Payment> Payments { get; set; }
            = new List<Payment>();
    }
}
