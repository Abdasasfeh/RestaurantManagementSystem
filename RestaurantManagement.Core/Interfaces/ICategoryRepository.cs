using System;
using System.Collections.Generic;
using System.Text;
using RestaurantManagement.Core.Entities;

namespace RestaurantManagement.Core.Interfaces
{
    public interface ICategoryRepository
       : IGenericRepository<Category>
    {
        Task<IReadOnlyList<Category>> GetActiveCategoriesAsync(
            CancellationToken cancellationToken = default);
    }
}
