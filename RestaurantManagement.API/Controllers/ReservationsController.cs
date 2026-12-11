
using Microsoft.AspNetCore.Mvc;
using RestaurantManagement.Core.DTOs.Reservations;
using RestaurantManagement.Core.Interfaces.Services;

namespace RestaurantManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReservationsController : ControllerBase
    {
        private readonly IReservationService _reservationService;

        public ReservationsController(
            IReservationService reservationService)
        {
            _reservationService = reservationService;
        }

        // GET: api/Reservations
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var reservations =
                await _reservationService.GetAllAsync();

            return Ok(reservations);
        }

        // GET: api/Reservations/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var reservation =
                await _reservationService.GetByIdAsync(id);

            if (reservation == null)
                return NotFound(new
                {
                    message = "Reservation not found."
                });

            return Ok(reservation);
        }

        // GET: api/Reservations/customer/1
        [HttpGet("customer/{customerId:int}")]
        public async Task<IActionResult> GetByCustomer(int customerId)
        {
            var reservations =
                await _reservationService.GetByCustomerAsync(
                    customerId);

            return Ok(reservations);
        }

        // GET: api/Reservations/date?date=2026-12-10
        [HttpGet("date")]
        public async Task<IActionResult> GetByDate(
            [FromQuery] DateTime date)
        {
            var reservations =
                await _reservationService.GetByDateAsync(date);

            return Ok(reservations);
        }

        // POST: api/Reservations
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateReservationDto dto)
        {
            try
            {
                var reservation =
                    await _reservationService.CreateAsync(dto);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = reservation.Id },
                    reservation);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // PUT: api/Reservations/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateReservationDto dto)
        {
            try
            {
                var updated =
                    await _reservationService.UpdateAsync(id, dto);

                if (!updated)
                    return NotFound(new
                    {
                        message = "Reservation not found."
                    });

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // DELETE: api/Reservations/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted =
                await _reservationService.DeleteAsync(id);

            if (!deleted)
                return NotFound(new
                {
                    message = "Reservation not found."
                });

            return NoContent();
        }
    }
}
