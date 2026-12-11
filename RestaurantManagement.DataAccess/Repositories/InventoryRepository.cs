using RestaurantManagement.Core.Entities;
using RestaurantManagement.Core.Interfaces;
using RestaurantManagement.DataAccess.Context;

namespace RestaurantManagement.DataAccess.Repositories
{
    public class InventoryRepository
        : GenericRepository<Inventory>, IInventoryRepository
    {
        public InventoryRepository(RestaurantDbContext context)
            : base(context)
        {
        }
    }
}