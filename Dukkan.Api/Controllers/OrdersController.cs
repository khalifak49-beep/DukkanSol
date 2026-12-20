using Dukkan.Application.Common;
using Dukkan.Application.Dtos;
using Dukkan.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Dukkan.Api.Controllers
{
    // Any logged-in customer or admin
    [Authorize(Roles = $"{Roles.Customer},{Roles.Admin}")]
    public class OrdersController : ApiControllerBase
    {
        private readonly IOrderService _service;

        public OrdersController(IOrderService service)
        {
            _service = service;
        }

        // GET api/orders   (Admin: every order)
        [Authorize(Roles = Roles.Admin)]
        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetAllAsync());

        // GET api/orders/mine   (the orders of the logged-in customer)
        [HttpGet("mine")]
        public async Task<IActionResult> GetMine()
        {
            var result = await _service.GetMineAsync(CurrentUserId);
            return result.Succeeded ? Ok(result.Data) : HandleError(result.Error!);
        }

        // GET api/orders/5   (owner or admin)
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id, CurrentUserId, IsAdmin);
            return result.Succeeded ? Ok(result.Data) : HandleError(result.Error!);
        }

        // POST api/orders   body: { "items": [ { "productId": 1, "quantity": 2 } ] }
        [HttpPost]
        public async Task<IActionResult> Create(CreateOrderDto dto)
        {
            var result = await _service.CreateAsync(CurrentUserId, dto);
            if (!result.Succeeded) return HandleError(result.Error!);

            return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result.Data);
        }

        // PATCH api/orders/5/status   body: { "status": "Shipped" }   (Admin)
        [Authorize(Roles = Roles.Admin)]
        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> UpdateStatus(int id, UpdateOrderStatusDto dto)
        {
            var result = await _service.UpdateStatusAsync(id, dto);
            return result.Succeeded ? NoContent() : HandleError(result.Error!);
        }
    }
}
