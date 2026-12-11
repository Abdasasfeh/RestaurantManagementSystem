
using RestaurantManagement.Core.DTOs.Reservations;

namespace RestaurantManagement.Core.Interfaces.Services
{
    public interface IReservationService
    {
        Task<IEnumerable<ReservationDto>> GetAllAsync();

        Task<ReservationDto?> GetByIdAsync(int id);

        Task<IEnumerable<ReservationDto>> GetByCustomerAsync(
            int customerId);

        Task<IEnumerable<ReservationDto>> GetByDateAsync(
            DateTime date);

        Task<ReservationDto> CreateAsync(
            CreateReservationDto dto);

        Task<bool> UpdateAsync(
            int id,
            UpdateReservationDto dto);

        Task<bool> DeleteAsync(int id);
    }
}
