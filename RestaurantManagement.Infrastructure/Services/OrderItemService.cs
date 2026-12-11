
using RestaurantManagement.Core.DTOs.OrderItems;
using RestaurantManagement.Core.Interfaces;
using RestaurantManagement.Core.Interfaces.Services;
using RestaurantManagement.Core.Entities;

namespace RestaurantManagement.Infrastructure.Services
{
    public class OrderItemService : IOrderItemService
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrderItemService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET ALL WITH SEARCH, PAGINATION AND SORTING
        public async Task<OrderItemPagedResultDto> GetAllAsync(
            int pageNumber = 1,
            int pageSize = 10,
            string? searchTerm = null,
            string? sortBy = "id",
            bool sortDescending = false)
        {
            if (pageNumber < 1)
                pageNumber = 1;

            if (pageSize < 1)
                pageSize = 10;

            if (pageSize > 100)
                pageSize = 100;

            var entities = await _unitOfWork.OrderItems.GetAllAsync();

            var items = new List<OrderItemDto>();

            foreach (var entity in entities)
            {
                items.Add(await MapToDtoAsync(entity));
            }

            // SEARCH
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                items = items.Where(x =>
                    x.MenuItemName.Contains(
                        searchTerm,
                        StringComparison.OrdinalIgnoreCase)
                    ||
                    x.OrderId.ToString().Contains(searchTerm)
                    ||
                    x.MenuItemId.ToString().Contains(searchTerm)
                ).ToList();
            }

            // SORTING
            items = sortBy?.ToLower() switch
            {
                "quantity" => sortDescending
                    ? items.OrderByDescending(x => x.Quantity).ToList()
                    : items.OrderBy(x => x.Quantity).ToList(),

                "unitprice" => sortDescending
                    ? items.OrderByDescending(x => x.UnitPrice).ToList()
                    : items.OrderBy(x => x.UnitPrice).ToList(),

                "totalprice" => sortDescending
                    ? items.OrderByDescending(x => x.TotalPrice).ToList()
                    : items.OrderBy(x => x.TotalPrice).ToList(),

                "orderid" => sortDescending
                    ? items.OrderByDescending(x => x.OrderId).ToList()
                    : items.OrderBy(x => x.OrderId).ToList(),

                "menuitemname" => sortDescending
                    ? items.OrderByDescending(x => x.MenuItemName).ToList()
                    : items.OrderBy(x => x.MenuItemName).ToList(),

                _ => sortDescending
                    ? items.OrderByDescending(x => x.Id).ToList()
                    : items.OrderBy(x => x.Id).ToList()
            };

            var totalCount = items.Count;

            var pagedItems = items
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return new OrderItemPagedResultDto
            {
                Items = pagedItems,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling(
                    (double)totalCount / pageSize)
            };
        }

        // GET BY ID
        public async Task<OrderItemDto?> GetByIdAsync(int id)
        {
            var item = await _unitOfWork.OrderItems.GetByIdAsync(id);

            if (item == null)
                return null;

            return await MapToDtoAsync(item);
        }

        // GET BY ORDER
        public async Task<IReadOnlyList<OrderItemDto>> GetByOrderAsync(
            int orderId)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(orderId);

            if (order == null)
                throw new ArgumentException("Order not found.");

            var items = await _unitOfWork.OrderItems.GetAllAsync();

            var result = new List<OrderItemDto>();

            foreach (var item in items.Where(x => x.OrderId == orderId))
            {
                result.Add(await MapToDtoAsync(item));
            }

            return result;
        }

        // CREATE
        public async Task<OrderItemDto> CreateAsync(
            CreateOrderItemDto dto)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(dto.OrderId);

            if (order == null)
                throw new ArgumentException("Order not found.");

            var menuItem = await _unitOfWork.MenuItems
                .GetByIdAsync(dto.MenuItemId);

            if (menuItem == null)
                throw new ArgumentException("Menu item not found.");

            if (!menuItem.IsAvailable)
                throw new ArgumentException("Menu item is not available.");

            if (dto.Quantity < 1)
                throw new ArgumentException("Quantity must be greater than zero.");

            var orderItem = new OrderItem
            {
                OrderId = dto.OrderId,
                MenuItemId = dto.MenuItemId,
                Quantity = dto.Quantity,
                UnitPrice = menuItem.Price
            };

            await _unitOfWork.OrderItems.AddAsync(orderItem);

            await _unitOfWork.SaveChangesAsync();

            await RecalculateOrderTotalAsync(dto.OrderId);

            return await MapToDtoAsync(orderItem);
        }

        // UPDATE
        public async Task<bool> UpdateAsync(
            int id,
            UpdateOrderItemDto dto)
        {
            var item = await _unitOfWork.OrderItems.GetByIdAsync(id);

            if (item == null)
                return false;

            if (dto.Quantity < 1)
                throw new ArgumentException(
                    "Quantity must be greater than zero.");

            item.Quantity = dto.Quantity;

            _unitOfWork.OrderItems.Update(item);

            await _unitOfWork.SaveChangesAsync();

            await RecalculateOrderTotalAsync(item.OrderId);

            return true;
        }

        // DELETE
        public async Task<bool> DeleteAsync(int id)
        {
            var item = await _unitOfWork.OrderItems.GetByIdAsync(id);

            if (item == null)
                return false;

            var orderId = item.OrderId;

            _unitOfWork.OrderItems.Delete(item);

            await _unitOfWork.SaveChangesAsync();

            await RecalculateOrderTotalAsync(orderId);

            return true;
        }

        // RECALCULATE ORDER TOTAL
        private async Task RecalculateOrderTotalAsync(int orderId)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(orderId);

            if (order == null)
                return;

            var items = await _unitOfWork.OrderItems.GetAllAsync();

            order.TotalAmount = items
                .Where(x => x.OrderId == orderId)
                .Sum(x => x.Quantity * x.UnitPrice);

            _unitOfWork.Orders.Update(order);

            await _unitOfWork.SaveChangesAsync();
        }

        // MAP ENTITY TO DTO
        private async Task<OrderItemDto> MapToDtoAsync(
            OrderItem item)
        {
            var menuItem = await _unitOfWork.MenuItems
                .GetByIdAsync(item.MenuItemId);

            return new OrderItemDto
            {
                Id = item.Id,
                OrderId = item.OrderId,
                MenuItemId = item.MenuItemId,
                MenuItemName = menuItem?.Name ?? "Unknown",
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                TotalPrice = item.Quantity * item.UnitPrice
            };
        }
    }
}
