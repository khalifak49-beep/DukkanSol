using Dukkan.Domain.Enums;
using Dukkan.Domain.Models.OrderModule;

namespace Dukkan.Domain.Models.PaymentModule
{
    public class Payment : BaseClass
    {
        public decimal Amount { get; set; }

        public PaymentMethod Method { get; set; }

        public DateTime PaidAt { get; set; }

        // FK, unique: one payment per order
        public int OrderId { get; set; }

        public Order Order { get; set; } = null!;
    }
}
