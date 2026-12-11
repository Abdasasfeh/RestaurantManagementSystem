using RestaurantManagement.Core.Entities;

namespace RestaurantManagement.Core.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        ICategoryRepository Categories { get; }
        ICustomerRepository Customers { get; }
        IMenuItemRepository MenuItems { get; }
        IOrderRepository Orders { get; }
        IOrderItemRepository OrderItems { get; }
        IPaymentRepository Payments { get; }
        IReservationRepository Reservations { get; }
        IRestaurantTableRepository RestaurantTables { get; }
        IRoleRepository Roles { get; }
        IUserRepository Users { get; }
        IUserRoleRepository UserRoles { get; }
        IInventoryRepository Inventories { get; }

        IGenericRepository<RefreshToken> RefreshTokens { get; }


        Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default);
    }
}