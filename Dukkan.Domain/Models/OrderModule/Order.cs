using Dukkan.Domain.Enums;
using Dukkan.Domain.Models.PaymentModule;
using Dukkan.Domain.Models.Users;

namespace Dukkan.Domain.Models.OrderModule
{
    public class Order : BaseClass
    {
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        // Rule 7: a new order starts as Pending
        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        public decimal TotalAmount { get; set; }

        public int CustomerId { get; set; }

        public Customer Customer { get; set; } = null!;

        public Payment? Payment { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        public void CalculateTotal()
            => TotalAmount = OrderItems.Sum(i => i.Quantity * i.UnitPrice);
    }
}
