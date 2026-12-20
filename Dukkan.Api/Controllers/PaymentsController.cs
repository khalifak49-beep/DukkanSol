using Dukkan.Application.Common;
using Dukkan.Application.Dtos;
using Dukkan.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Dukkan.Api.Controllers
{
    [Authorize(Roles = $"{Roles.Customer},{Roles.Admin}")]
    public class PaymentsController : ApiControllerBase
    {
        private readonly IPaymentService _service;

        public PaymentsController(IPaymentService service)
        {
            _service = service;
        }

        // GET api/payments   (Admin)
        [Authorize(Roles = Roles.Admin)]
        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetAllAsync());

        // GET api/payments/5   (Admin)
        [Authorize(Roles = Roles.Admin)]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var payment = await _service.GetByIdAsync(id);
            return payment is null ? NotFound() : Ok(payment);
        }

        // GET api/payments/order/5   (owner of the order or admin)
        [HttpGet("order/{orderId:int}")]
        public async Task<IActionResult> GetByOrderId(int orderId)
        {
            var result = await _service.GetByOrderIdAsync(orderId, CurrentUserId, IsAdmin);
            return result.Succeeded ? Ok(result.Data) : HandleError(result.Error!);
        }

        // POST api/payments   body: { "orderId": 1, "method": "Card" }   (owner of the order or admin)
        [HttpPost]
        public async Task<IActionResult> Create(CreatePaymentDto dto)
        {
            var result = await _service.CreateAsync(dto, CurrentUserId, IsAdmin);
            if (!result.Succeeded) return HandleError(result.Error!);

            return CreatedAtAction(nameof(GetByOrderId), new { orderId = result.Data!.OrderId }, result.Data);
        }
    }
}
