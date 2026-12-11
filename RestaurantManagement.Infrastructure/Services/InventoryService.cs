
using RestaurantManagement.Core.DTOs.Inventory;
using RestaurantManagement.Core.Entities;
using RestaurantManagement.Core.Interfaces;
using RestaurantManagement.Core.Interfaces.Services;

namespace RestaurantManagement.Infrastructure.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly IUnitOfWork _unitOfWork;

        public InventoryService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // Get all inventory records
        public async Task<IEnumerable<InventoryResponseDto>> GetAllAsync()
        {
            var inventories = await _unitOfWork.Inventories.GetAllAsync();

            return inventories.Select(MapToDto).ToList();
        }

        // Get inventory by ID
        public async Task<InventoryResponseDto?> GetByIdAsync(int id)
        {
            var inventory = await _unitOfWork.Inventories.GetByIdAsync(id);

            if (inventory == null)
                return null;

            return MapToDto(inventory);
        }

        // Create inventory
        public async Task<InventoryResponseDto> CreateAsync(
            CreateInventoryDto dto)
        {
            var inventory = new Inventory
            {
                Name = dto.Name.Trim(),
                Quantity = dto.Quantity,
                Unit = dto.Unit.Trim(),
                MinimumQuantity = dto.MinimumQuantity,
                LastUpdated = DateTime.UtcNow
            };

            await _unitOfWork.Inventories.AddAsync(inventory);

            await _unitOfWork.SaveChangesAsync();

            return MapToDto(inventory);
        }

        // Update inventory
        public async Task<InventoryResponseDto?> UpdateAsync(
            int id,
            UpdateInventoryDto dto)
        {
            var inventory = await _unitOfWork.Inventories.GetByIdAsync(id);

            if (inventory == null)
                return null;

            inventory.Name = dto.Name.Trim();
            inventory.Quantity = dto.Quantity;
            inventory.Unit = dto.Unit.Trim();
            inventory.MinimumQuantity = dto.MinimumQuantity;
            inventory.LastUpdated = DateTime.UtcNow;

            _unitOfWork.Inventories.Update(inventory);

            await _unitOfWork.SaveChangesAsync();

            return MapToDto(inventory);
        }

        // Delete inventory
        public async Task<bool> DeleteAsync(int id)
        {
            var inventory = await _unitOfWork.Inventories.GetByIdAsync(id);

            if (inventory == null)
                return false;

            _unitOfWork.Inventories.Delete(inventory);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        // Search, filter, sort and paginate
        public async Task<(IEnumerable<InventoryResponseDto> Items, int TotalCount)>
            GetPagedAsync(
                int pageNumber,
                int pageSize,
                string? searchTerm,
                bool lowStockOnly,
                string? sortBy,
                bool sortDescending)
        {
            searchTerm = searchTerm?.Trim();

            // Filtering
            System.Linq.Expressions.Expression<Func<Inventory, bool>>? predicate = null;

            if (!string.IsNullOrWhiteSpace(searchTerm) && lowStockOnly)
            {
                predicate = x =>
                    x.Name.Contains(searchTerm) &&
                    x.Quantity <= x.MinimumQuantity;
            }
            else if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                predicate = x => x.Name.Contains(searchTerm);
            }
            else if (lowStockOnly)
            {
                predicate = x => x.Quantity <= x.MinimumQuantity;
            }

            // Sorting
            Func<IQueryable<Inventory>, IOrderedQueryable<Inventory>> orderBy =
                sortBy?.Trim().ToLower() switch
                {
                    "quantity" => sortDescending
                        ? q => q.OrderByDescending(x => x.Quantity)
                        : q => q.OrderBy(x => x.Quantity),

                    "minimumquantity" => sortDescending
                        ? q => q.OrderByDescending(x => x.MinimumQuantity)
                        : q => q.OrderBy(x => x.MinimumQuantity),

                    "lastupdated" => sortDescending
                        ? q => q.OrderByDescending(x => x.LastUpdated)
                        : q => q.OrderBy(x => x.LastUpdated),

                    "unit" => sortDescending
                        ? q => q.OrderByDescending(x => x.Unit)
                        : q => q.OrderBy(x => x.Unit),

                    _ => sortDescending
                        ? q => q.OrderByDescending(x => x.Name)
                        : q => q.OrderBy(x => x.Name)
                };

            var result = await _unitOfWork.Inventories.GetPagedAsync(
                pageNumber,
                pageSize,
                predicate,
                orderBy);

            return (
                result.Items.Select(MapToDto).ToList(),
                result.TotalCount
            );
        }

        // Mapping Entity to DTO
        private static InventoryResponseDto MapToDto(Inventory inventory)
        {
            return new InventoryResponseDto
            {
                Id = inventory.Id,
                Name = inventory.Name,
                Quantity = inventory.Quantity,
                Unit = inventory.Unit,
                MinimumQuantity = inventory.MinimumQuantity,
                LastUpdated = inventory.LastUpdated
            };
        }
    }
}
