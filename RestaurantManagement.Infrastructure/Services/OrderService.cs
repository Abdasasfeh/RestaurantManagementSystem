using RestaurantManagement.Core.DTOs.Orders;
using RestaurantManagement.Core.Entities;
using RestaurantManagement.Core.Interfaces;
using RestaurantManagement.Core.Interfaces.Services;

namespace RestaurantManagement.Infrastructure.Services
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrderService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // Get all orders
        public async Task<IEnumerable<OrderDto>> GetAllAsync()
        {
            var orders = await _unitOfWork.Orders.GetAllAsync();

            var result = new List<OrderDto>();

            foreach (var order in orders)
            {
                result.Add(await MapToDtoAsync(order));
            }

            return result;
        }

        // Get order by ID
        public async Task<OrderDto?> GetByIdAsync(int id)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(id);

            if (order == null)
                return null;

            return await MapToDtoAsync(order);
        }

        // Get orders by customer ID
        public async Task<IEnumerable<OrderDto>> GetByCustomerAsync(
            int customerId)
        {
            var orders = await _unitOfWork.Orders.FindAsync(
                o => o.CustomerId == customerId);

            var result = new List<OrderDto>();

            foreach (var order in orders)
            {
                result.Add(await MapToDtoAsync(order));
            }

            return result;
        }

        // Get Customer ID using User ID
        public async Task<int?> GetCustomerIdByUserIdAsync(int userId)
        {
            var customers = await _unitOfWork.Customers.FindAsync(
                c => c.UserId == userId);

            return customers.FirstOrDefault()?.Id;
        }

        // Check if order belongs to a specific user
        public async Task<bool> IsOrderOwnedByUserAsync(
            int orderId,
            int userId)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(orderId);

            if (order == null || !order.CustomerId.HasValue)
                return false;

            var customer = await _unitOfWork.Customers.GetByIdAsync(
                order.CustomerId.Value);

            return customer != null && customer.UserId == userId;
        }

        // Create new order
        public async Task<OrderDto> CreateAsync(CreateOrderDto dto)
        {
            if (dto.Items == null || !dto.Items.Any())
                throw new ArgumentException(
                    "Order must contain at least one item.");

            if (dto.Items.Any(i => i.Quantity <= 0))
                throw new ArgumentException(
                    "Item quantity must be greater than zero.");

            if (dto.CustomerId.HasValue)
            {
                var customer = await _unitOfWork.Customers
                    .GetByIdAsync(dto.CustomerId.Value);

                if (customer == null)
                    throw new ArgumentException(
                        "Customer does not exist.");
            }

            if (dto.RestaurantTableId.HasValue)
            {
                var table = await _unitOfWork.RestaurantTables
                    .GetByIdAsync(dto.RestaurantTableId.Value);

                if (table == null)
                    throw new ArgumentException(
                        "Restaurant table does not exist.");
            }

            decimal totalAmount = 0;

            var preparedItems =
                new List<(MenuItem MenuItem, int Quantity)>();

            foreach (var item in dto.Items)
            {
                var menuItem = await _unitOfWork.MenuItems
                    .GetByIdAsync(item.MenuItemId);

                if (menuItem == null)
                    throw new ArgumentException(
                        $"Menu item {item.MenuItemId} does not exist.");

                if (!menuItem.IsAvailable)
                    throw new ArgumentException(
                        $"Menu item {menuItem.Name} is not available.");

                totalAmount += menuItem.Price * item.Quantity;

                preparedItems.Add((menuItem, item.Quantity));
            }

            var order = new Order
            {
                OrderDate = DateTime.UtcNow,
                Status = "Pending",
                TotalAmount = totalAmount,
                CustomerId = dto.CustomerId,
                RestaurantTableId = dto.RestaurantTableId
            };

            await _unitOfWork.Orders.AddAsync(order);

            await _unitOfWork.SaveChangesAsync();

            foreach (var item in preparedItems)
            {
                var orderItem = new OrderItem
                {
                    OrderId = order.Id,
                    MenuItemId = item.MenuItem.Id,
                    Quantity = item.Quantity,
                    UnitPrice = item.MenuItem.Price
                };

                await _unitOfWork.OrderItems.AddAsync(orderItem);
            }

            await _unitOfWork.SaveChangesAsync();

            return await MapToDtoAsync(order);
        }

        // Update complete order
        public async Task<OrderDto?> UpdateAsync(
            int id,
            UpdateOrderDto dto)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(id);

            if (order == null)
                return null;

            // Validate order items
            if (dto.Items == null || !dto.Items.Any())
                throw new ArgumentException(
                    "Order must contain at least one item.");

            if (dto.Items.Any(i => i.Quantity <= 0))
                throw new ArgumentException(
                    "Item quantity must be greater than zero.");

            // Validate customer
            if (dto.CustomerId.HasValue)
            {
                var customer = await _unitOfWork.Customers
                    .GetByIdAsync(dto.CustomerId.Value);

                if (customer == null)
                    throw new ArgumentException(
                        "Customer does not exist.");
            }

            // Validate restaurant table
            if (dto.RestaurantTableId.HasValue)
            {
                var table = await _unitOfWork.RestaurantTables
                    .GetByIdAsync(dto.RestaurantTableId.Value);

                if (table == null)
                    throw new ArgumentException(
                        "Restaurant table does not exist.");
            }

            // Validate menu items and calculate total
            decimal totalAmount = 0;

            var preparedItems =
                new List<(MenuItem MenuItem, int Quantity)>();

            foreach (var item in dto.Items)
            {
                var menuItem = await _unitOfWork.MenuItems
                    .GetByIdAsync(item.MenuItemId);

                if (menuItem == null)
                    throw new ArgumentException(
                        $"Menu item {item.MenuItemId} does not exist.");

                if (!menuItem.IsAvailable)
                    throw new ArgumentException(
                        $"Menu item {menuItem.Name} is not available.");

                totalAmount += menuItem.Price * item.Quantity;

                preparedItems.Add((menuItem, item.Quantity));
            }

            // Remove old order items
            var oldItems = await _unitOfWork.OrderItems.FindAsync(
                oi => oi.OrderId == id);

            foreach (var oldItem in oldItems)
            {
                _unitOfWork.OrderItems.Delete(oldItem);
            }

            // Update order information
            order.CustomerId = dto.CustomerId;
            order.RestaurantTableId = dto.RestaurantTableId;
            order.TotalAmount = totalAmount;

            _unitOfWork.Orders.Update(order);

            // Add updated order items
            foreach (var item in preparedItems)
            {
                var orderItem = new OrderItem
                {
                    OrderId = order.Id,
                    MenuItemId = item.MenuItem.Id,
                    Quantity = item.Quantity,
                    UnitPrice = item.MenuItem.Price
                };

                await _unitOfWork.OrderItems.AddAsync(orderItem);
            }

            await _unitOfWork.SaveChangesAsync();

            return await MapToDtoAsync(order);
        }


        // Update order status
        public async Task<bool> UpdateStatusAsync(int id, string status)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(id);

            if (order == null)
                return false;

            var allowedStatuses = new[]
            {
                "Pending",
                "Preparing",
                "Ready",
                "Completed",
                "Cancelled"
            };

            if (!allowedStatuses.Contains(status))
                throw new ArgumentException(
                    "Invalid order status.");

            order.Status = status;

            _unitOfWork.Orders.Update(order);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        // Delete order
        public async Task<bool> DeleteAsync(int id)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(id);

            if (order == null)
                return false;

            _unitOfWork.Orders.Delete(order);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        // Map Order entity to OrderDto
        private async Task<OrderDto> MapToDtoAsync(Order order)
        {
            var orderItems = await _unitOfWork.OrderItems.FindAsync(
                oi => oi.OrderId == order.Id);

            var items = new List<OrderItemDto>();

            foreach (var item in orderItems)
            {
                var menuItem = await _unitOfWork.MenuItems
                    .GetByIdAsync(item.MenuItemId);

                items.Add(new OrderItemDto
                {
                    Id = item.Id,
                    MenuItemId = item.MenuItemId,
                    MenuItemName = menuItem?.Name ?? "Unknown",
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    SubTotal = item.Quantity * item.UnitPrice
                });
            }

            return new OrderDto
            {
                Id = order.Id,
                OrderDate = order.OrderDate,
                Status = order.Status,
                TotalAmount = order.TotalAmount,
                CustomerId = order.CustomerId,
                RestaurantTableId = order.RestaurantTableId,
                Items = items
            };
        }
    }
}

