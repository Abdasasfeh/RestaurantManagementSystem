using RestaurantManagement.Core.Entities;
using RestaurantManagement.Core.Interfaces;
using RestaurantManagement.DataAccess.Context;

namespace RestaurantManagement.DataAccess.Repositories
{
    public class CustomerRepository
        : GenericRepository<Customer>, ICustomerRepository
    {
        public CustomerRepository(RestaurantDbContext context)
            : base(context)
        {
        }
    }
}