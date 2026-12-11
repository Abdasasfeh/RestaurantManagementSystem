using RestaurantManagement.Core.Entities;
using RestaurantManagement.Core.Interfaces;
using RestaurantManagement.DataAccess.Context;

namespace RestaurantManagement.DataAccess.Repositories
{
    public class PaymentRepository
        : GenericRepository<Payment>, IPaymentRepository
    {
        public PaymentRepository(RestaurantDbContext context)
            : base(context)
        {
        }
    }
}