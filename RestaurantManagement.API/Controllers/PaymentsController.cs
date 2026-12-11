
using Microsoft.AspNetCore.Mvc;
using RestaurantManagement.Core.DTOs.Payments;
using RestaurantManagement.Core.Interfaces.Services;

namespace RestaurantManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentsController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        // GET: api/Payments
        // Pagination, Searching, Filtering and Sorting
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? searchTerm = null,
            [FromQuery] string? sortBy = null,
            [FromQuery] bool sortDescending = false,
            [FromQuery] string? status = null,
            [FromQuery] int? orderId = null)
        {
            var result = await _paymentService.GetPagedAsync(
                pageNumber,
                pageSize,
                searchTerm,
                sortBy,
                sortDescending,
                status,
                orderId);

            return Ok(result);
        }

        // GET: api/Payments/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var payment = await _paymentService.GetByIdAsync(id);

            if (payment == null)
                return NotFound();

            return Ok(payment);
        }

        // GET: api/Payments/order/5
        [HttpGet("order/{orderId:int}")]
        public async Task<IActionResult> GetByOrderId(int orderId)
        {
            var payments = await _paymentService.GetByOrderIdAsync(orderId);

            return Ok(payments);
        }

        // POST: api/Payments
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreatePaymentDto dto)
        {
            var payment = await _paymentService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = payment.Id },
                payment);
        }

        // PUT: api/Payments/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdatePaymentDto dto)
        {
            var payment = await _paymentService.UpdateAsync(id, dto);

            if (payment == null)
                return NotFound();

            return Ok(payment);
        }

        // DELETE: api/Payments/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _paymentService.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
