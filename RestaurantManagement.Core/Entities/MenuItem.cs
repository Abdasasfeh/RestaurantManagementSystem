using System;
using System.Collections.Generic;
using System.Text;

namespace RestaurantManagement.Core.Entities
{
    public class MenuItem
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public bool IsAvailable { get; set; } = true;

        public int CategoryId { get; set; }

        public Category Category { get; set; } = null!;
    }
}
