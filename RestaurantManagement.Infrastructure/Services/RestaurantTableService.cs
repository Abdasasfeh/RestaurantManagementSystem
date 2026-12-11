
using RestaurantManagement.Core.DTOs.RestaurantTables;
using RestaurantManagement.Core.Entities;
using RestaurantManagement.Core.Interfaces;
using RestaurantManagement.Core.Interfaces.Services;

namespace RestaurantManagement.Infrastructure.Services
{
    public class RestaurantTableService : IRestaurantTableService
    {
        private readonly IUnitOfWork _unitOfWork;

        public RestaurantTableService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IReadOnlyList<RestaurantTableDto>>
            GetAllAsync()
        {
            var tables = await _unitOfWork.RestaurantTables.GetAllAsync();

            return tables.Select(MapToDto).ToList();
        }

        public async Task<RestaurantTableDto?> GetByIdAsync(int id)
        {
            var table = await _unitOfWork.RestaurantTables.GetByIdAsync(id);

            if (table == null)
                return null;

            return MapToDto(table);
        }

        public async Task<IReadOnlyList<RestaurantTableDto>>
            GetAvailableAsync()
        {
            var tables = await _unitOfWork.RestaurantTables.GetAllAsync();

            return tables
                .Where(t => t.IsAvailable)
                .Select(MapToDto)
                .ToList();
        }

        public async Task<RestaurantTableDto> CreateAsync(
            CreateRestaurantTableDto dto)
        {
            var table = new RestaurantTable
            {
                TableNumber = dto.TableNumber,
                Capacity = dto.Capacity,
                IsAvailable = true
            };

            await _unitOfWork.RestaurantTables.AddAsync(table);

            await _unitOfWork.SaveChangesAsync();

            return MapToDto(table);
        }

        public async Task<bool> UpdateAsync(
            int id,
            UpdateRestaurantTableDto dto)
        {
            var table = await _unitOfWork.RestaurantTables.GetByIdAsync(id);

            if (table == null)
                return false;

            table.TableNumber = dto.TableNumber;
            table.Capacity = dto.Capacity;
            table.IsAvailable = dto.IsAvailable;

            _unitOfWork.RestaurantTables.Update(table);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var table = await _unitOfWork.RestaurantTables.GetByIdAsync(id);

            if (table == null)
                return false;

            _unitOfWork.RestaurantTables.Delete(table);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        private static RestaurantTableDto MapToDto(
            RestaurantTable table)
        {
            return new RestaurantTableDto
            {
                Id = table.Id,
                TableNumber = table.TableNumber,
                Capacity = table.Capacity,
                IsAvailable = table.IsAvailable
            };
        }
    }
}
