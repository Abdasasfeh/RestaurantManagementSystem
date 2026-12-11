using RestaurantManagement.Core.Entities;
using RestaurantManagement.Core.Interfaces;
using RestaurantManagement.DataAccess.Context;

namespace RestaurantManagement.DataAccess.Repositories
{
    public class RestaurantTableRepository
        : GenericRepository<RestaurantTable>,
          IRestaurantTableRepository
    {
        public RestaurantTableRepository(RestaurantDbContext context)
            : base(context)
        {
        }
    }
}