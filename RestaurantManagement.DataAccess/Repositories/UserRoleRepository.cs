using RestaurantManagement.Core.Entities;
using RestaurantManagement.Core.Interfaces;
using RestaurantManagement.DataAccess.Context;

namespace RestaurantManagement.DataAccess.Repositories
{
    public class UserRoleRepository
        : GenericRepository<UserRole>, IUserRoleRepository
    {
        public UserRoleRepository(RestaurantDbContext context)
            : base(context)
        {
        }
    }
}