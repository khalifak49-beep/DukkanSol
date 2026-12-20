using Dukkan.Domain.Models.ProductModule;

namespace Dukkan.Domain.Models.OrderModule
{
    public class OrderItem : BaseClass
    {
        public int Quantity { get; set; }

        // Rule 3: the price at the moment of buying
        public decimal UnitPrice { get; set; }

        public int OrderId { get; set; }

        public Order Order { get; set; } = null!;

        public int ProductId { get; set; }

        public Product Product { get; set; } = null!;
    }
}
