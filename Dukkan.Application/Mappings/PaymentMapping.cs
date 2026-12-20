using Dukkan.Application.Dtos;
using Dukkan.Domain.Models.PaymentModule;

namespace Dukkan.Application.Mappings
{
    public static class PaymentMapping
    {
        public static PaymentDto ToDto(this Payment p)
        {
            return new PaymentDto(
                p.Id,
                p.OrderId,
                p.Amount,
                p.Method.ToString(),
                p.PaidAt);
        }
    }
}
