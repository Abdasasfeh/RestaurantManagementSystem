namespace RestaurantManagement.Core.DTOs.Customers
{
    public class UpdateCustomerDto
    {
        public string FullName { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string? Email { get; set; }
    }
}