using RestaurantManagement.Core.Entities;
using RestaurantManagement.Core.Interfaces;
using RestaurantManagement.DataAccess.Context;

namespace RestaurantManagement.DataAccess.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly RestaurantDbContext _context;

        public ICategoryRepository Categories { get; }
        public ICustomerRepository Customers { get; }
        public IMenuItemRepository MenuItems { get; }
        public IOrderRepository Orders { get; }
        public IOrderItemRepository OrderItems { get; }
        public IPaymentRepository Payments { get; }
        public IReservationRepository Reservations { get; }
        public IRestaurantTableRepository RestaurantTables { get; }
        public IRoleRepository Roles { get; }
        public IUserRepository Users { get; }
        public IUserRoleRepository UserRoles { get; }
        public IInventoryRepository Inventories { get; }

        public IGenericRepository<RefreshToken> RefreshTokens { get; }


        public UnitOfWork(
            RestaurantDbContext context,
            ICategoryRepository categories,
            ICustomerRepository customers,
            IMenuItemRepository menuItems,
            IOrderRepository orders,
            IOrderItemRepository orderItems,
            IPaymentRepository payments,
            IReservationRepository reservations,
            IRestaurantTableRepository restaurantTables,
            IRoleRepository roles,
            IUserRepository users,
            IUserRoleRepository userRoles,
            IInventoryRepository inventory,


IGenericRepository<RefreshToken> refreshTokens


)
        {
            _context = context;

            Categories = categories;
            Customers = customers;
            MenuItems = menuItems;
            Orders = orders;
            OrderItems = orderItems;
            Payments = payments;
            Reservations = reservations;
            RestaurantTables = restaurantTables;
            Roles = roles;
            Users = users;
            UserRoles = userRoles;
            Inventories = inventory;

            RefreshTokens = refreshTokens;

        }

        public async Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}