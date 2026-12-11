using System;
using System.Collections.Generic;
using System.Text;

using RestaurantManagement.Core.Entities;
using RestaurantManagement.Core.Interfaces;
using RestaurantManagement.DataAccess.Context;
namespace RestaurantManagement.DataAccess.Repositories
{
    public class MenuItemRepository
        : GenericRepository<MenuItem>, IMenuItemRepository
    {
        public MenuItemRepository(RestaurantDbContext context)
            : base(context)
        {
        }
    }
}
