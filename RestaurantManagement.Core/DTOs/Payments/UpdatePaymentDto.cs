namespace RestaurantManagement.Core.DTOs.Payments
{
    public class UpdatePaymentDto
    {
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}