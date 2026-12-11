
using RestaurantManagement.Core.DTOs.Reservations;
using RestaurantManagement.Core.Interfaces;
using RestaurantManagement.Core.Interfaces.Services;

namespace RestaurantManagement.Infrastructure.Services
{
    public class ReservationService : IReservationService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ReservationService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<ReservationDto>> GetAllAsync()
        {
            var reservations =
                await _unitOfWork.Reservations.GetAllAsync();

            return reservations.Select(r => new ReservationDto
            {
                Id = r.Id,
                ReservationDate = r.ReservationDate,
                NumberOfGuests = r.NumberOfGuests,
                Status = r.Status,
                CustomerId = r.CustomerId,
                RestaurantTableId = r.RestaurantTableId
            });
        }

        public async Task<ReservationDto?> GetByIdAsync(int id)
        {
            var reservation =
                await _unitOfWork.Reservations.GetByIdAsync(id);

            if (reservation == null)
                return null;

            return MapToDto(reservation);
        }

        public async Task<IEnumerable<ReservationDto>>
            GetByCustomerAsync(int customerId)
        {
            var reservations =
                await _unitOfWork.Reservations.FindAsync(
                    r => r.CustomerId == customerId);

            return reservations.Select(MapToDto);
        }

        public async Task<IEnumerable<ReservationDto>>
            GetByDateAsync(DateTime date)
        {
            var reservations =
                await _unitOfWork.Reservations.FindAsync(
                    r => r.ReservationDate.Date == date.Date);

            return reservations.Select(MapToDto);
        }

        public async Task<ReservationDto> CreateAsync(
            CreateReservationDto dto)
        {
            if (dto.ReservationDate <= DateTime.Now)
                throw new ArgumentException(
                    "Reservation date must be in the future.");

            if (dto.NumberOfGuests <= 0)
                throw new ArgumentException(
                    "Number of guests must be greater than zero.");

            var customer =
                await _unitOfWork.Customers.GetByIdAsync(dto.CustomerId);

            if (customer == null)
                throw new ArgumentException(
                    "Customer does not exist.");

            var table =
                await _unitOfWork.RestaurantTables.GetByIdAsync(
                    dto.RestaurantTableId);

            if (table == null)
                throw new ArgumentException(
                    "Restaurant table does not exist.");

            if (!table.IsAvailable)
                throw new ArgumentException(
                    "Restaurant table is not available.");

            if (dto.NumberOfGuests > table.Capacity)
                throw new ArgumentException(
                    "Number of guests exceeds table capacity.");

            var existingReservations =
                await _unitOfWork.Reservations.FindAsync(
                    r => r.RestaurantTableId == dto.RestaurantTableId
                    && r.ReservationDate.Date == dto.ReservationDate.Date
                    && r.Status != "Cancelled");

            if (existingReservations.Any())
                throw new ArgumentException(
                    "This table already has a reservation on this date.");

            var reservation =
                new RestaurantManagement.Core.Entities.Reservation
                {
                    ReservationDate = dto.ReservationDate,
                    NumberOfGuests = dto.NumberOfGuests,
                    Status = "Pending",
                    CustomerId = dto.CustomerId,
                    RestaurantTableId = dto.RestaurantTableId
                };

            await _unitOfWork.Reservations.AddAsync(reservation);

            await _unitOfWork.SaveChangesAsync();

            return MapToDto(reservation);
        }

        public async Task<bool> UpdateAsync(
            int id,
            UpdateReservationDto dto)
        {
            var reservation =
                await _unitOfWork.Reservations.GetByIdAsync(id);

            if (reservation == null)
                return false;

            if (dto.ReservationDate <= DateTime.Now)
                throw new ArgumentException(
                    "Reservation date must be in the future.");

            if (dto.NumberOfGuests <= 0)
                throw new ArgumentException(
                    "Number of guests must be greater than zero.");

            var customer =
                await _unitOfWork.Customers.GetByIdAsync(dto.CustomerId);

            if (customer == null)
                throw new ArgumentException(
                    "Customer does not exist.");

            var table =
                await _unitOfWork.RestaurantTables.GetByIdAsync(
                    dto.RestaurantTableId);

            if (table == null)
                throw new ArgumentException(
                    "Restaurant table does not exist.");

            if (dto.NumberOfGuests > table.Capacity)
                throw new ArgumentException(
                    "Number of guests exceeds table capacity.");

            var allowedStatuses = new[]
            {
                "Pending",
                "Confirmed",
                "Cancelled",
                "Completed"
            };

            if (!allowedStatuses.Contains(dto.Status))
                throw new ArgumentException(
                    "Invalid reservation status.");

            var conflicts =
                await _unitOfWork.Reservations.FindAsync(
                    r => r.Id != id
                    && r.RestaurantTableId == dto.RestaurantTableId
                    && r.ReservationDate.Date == dto.ReservationDate.Date
                    && r.Status != "Cancelled");

            if (conflicts.Any())
                throw new ArgumentException(
                    "This table already has a reservation on this date.");

            reservation.ReservationDate = dto.ReservationDate;
            reservation.NumberOfGuests = dto.NumberOfGuests;
            reservation.Status = dto.Status;
            reservation.CustomerId = dto.CustomerId;
            reservation.RestaurantTableId = dto.RestaurantTableId;

            _unitOfWork.Reservations.Update(reservation);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var reservation =
                await _unitOfWork.Reservations.GetByIdAsync(id);

            if (reservation == null)
                return false;

            _unitOfWork.Reservations.Delete(reservation);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        private static ReservationDto MapToDto(
            RestaurantManagement.Core.Entities.Reservation reservation)
        {
            return new ReservationDto
            {
                Id = reservation.Id,
                ReservationDate = reservation.ReservationDate,
                NumberOfGuests = reservation.NumberOfGuests,
                Status = reservation.Status,
                CustomerId = reservation.CustomerId,
                RestaurantTableId = reservation.RestaurantTableId
            };
        }
    }
}
