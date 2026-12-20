using Dukkan.Application.Common;
using Dukkan.Application.Dtos;
using Dukkan.Application.Interfaces;
using Dukkan.Application.Mappings;
using Dukkan.Domain.Models.Users;

namespace Dukkan.Application.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customers;

        public CustomerService(ICustomerRepository customers)
        {
            _customers = customers;
        }

        public async Task<IReadOnlyList<CustomerDto>> GetAllAsync()
        {
            var list = await _customers.GetAllAsync();
            return list.Select(c => c.ToDto()).ToList();
        }

        public async Task<CustomerDto?> GetByIdAsync(int id)
        {
            var customer = await _customers.GetByIdAsync(id);
            return customer?.ToDto();
        }

        public async Task<Result<CustomerDto>> CreateAsync(CreateCustomerDto dto)
        {
            var email = dto.Email.Trim().ToLowerInvariant();
            if (await _customers.EmailExistsAsync(email))
                return Error.Conflict($"A customer with email '{email}' already exists.");

            var customer = new Customer
            {
                FullName = dto.FullName,
                Email = email,
                PhoneNumber = dto.PhoneNumber,
                Address = dto.Address
            };

            await _customers.AddAsync(customer);
            await _customers.SaveChangesAsync();
            return customer.ToDto();
        }

        public async Task<Result> UpdateAsync(int id, UpdateCustomerDto dto)
        {
            var customer = await _customers.GetByIdAsync(id);
            if (customer is null) return Error.NotFound($"Customer {id} was not found.");

            var email = dto.Email.Trim().ToLowerInvariant();
            if (await _customers.EmailExistsAsync(email, excludeCustomerId: id))
                return Error.Conflict($"A customer with email '{email}' already exists.");

            customer.FullName = dto.FullName;
            customer.Email = email;
            customer.PhoneNumber = dto.PhoneNumber;
            customer.Address = dto.Address;
            await _customers.SaveChangesAsync();
            return Result.Success();
        }

        public async Task<Result> DeleteAsync(int id)
        {
            var customer = await _customers.GetByIdAsync(id);
            if (customer is null) return Error.NotFound($"Customer {id} was not found.");

            if (await _customers.HasOrdersAsync(id))
                return Error.Conflict("Cannot delete a customer who has orders.");

            _customers.Delete(customer);
            await _customers.SaveChangesAsync();
            return Result.Success();
        }
    }
}
