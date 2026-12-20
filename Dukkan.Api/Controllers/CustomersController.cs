using Dukkan.Application.Dtos;
using Dukkan.Application.Services;
using Dukkan.Application.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Dukkan.Api.Controllers
{
    // Managing customers is an admin job. Customers create their own profile via POST api/auth/register.
    [Authorize(Roles = Roles.Admin)]
    public class CustomersController : ApiControllerBase
    {
        private readonly ICustomerService _service;
        private readonly IOrderService _orders;

        public CustomersController(ICustomerService service, IOrderService orders)
        {
            _service = service;
            _orders = orders;
        }

        // GET api/customers
        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetAllAsync());

        // GET api/customers/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var customer = await _service.GetByIdAsync(id);
            return customer is null ? NotFound() : Ok(customer);
        }

        // GET api/customers/5/orders
        [HttpGet("{id:int}/orders")]
        public async Task<IActionResult> GetOrders(int id)
        {
            var result = await _orders.GetByCustomerIdAsync(id);
            return result.Succeeded ? Ok(result.Data) : HandleError(result.Error!);
        }

        // POST api/customers
        [HttpPost]
        public async Task<IActionResult> Create(CreateCustomerDto dto)
        {
            var result = await _service.CreateAsync(dto);
            if (!result.Succeeded) return HandleError(result.Error!);

            return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result.Data);
        }

        // PUT api/customers/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateCustomerDto dto)
        {
            var result = await _service.UpdateAsync(id, dto);
            return result.Succeeded ? NoContent() : HandleError(result.Error!);
        }

        // DELETE api/customers/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteAsync(id);
            return result.Succeeded ? NoContent() : HandleError(result.Error!);
        }
    }
}
