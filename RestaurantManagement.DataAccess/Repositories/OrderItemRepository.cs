using RestaurantManagement.Core.Entities;
using RestaurantManagement.Core.Interfaces;
using RestaurantManagement.DataAccess.Context;

namespace RestaurantManagement.DataAccess.Repositories
{
    public class OrderItemRepository
        : GenericRepository<OrderItem>, IOrderItemRepository
    {
        public OrderItemRepository(RestaurantDbContext context)
            : base(context)
        {
        }
    }
}