namespace RestaurantManagement.Core.DTOs.Payments
{
    public class CreatePaymentDto
    {
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public int OrderId { get; set; }
    }
}