using Dukkan.Application.Dtos;
using Dukkan.Domain.Models.Users;

namespace Dukkan.Application.Mappings
{
    public static class CustomerMapping
    {
        public static CustomerDto ToDto(this Customer c)
        {
            return new CustomerDto(
                c.Id,
                c.FullName,
                c.Email,
                c.PhoneNumber,
                c.Address);
        }
    }
}
