using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

using RestaurantManagement.Core.Entities;
using RestaurantManagement.Core.Interfaces;
using RestaurantManagement.DataAccess.Context;
namespace RestaurantManagement.DataAccess.Repositories
{
    public class CategoryRepository
        : GenericRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(RestaurantDbContext context)
            : base(context)
        {
        }

        public async Task<IReadOnlyList<Category>>
            GetActiveCategoriesAsync(
                CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(c => c.IsActive)
                .ToListAsync(cancellationToken);
        }
    }
}
