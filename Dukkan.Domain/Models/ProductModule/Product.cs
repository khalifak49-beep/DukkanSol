using Dukkan.Domain.Models.OrderModule;

namespace Dukkan.Domain.Models.ProductModule
{
    public class Product : BaseClass
    {
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public int StockQuantity { get; set; }

        public int CategoryId { get; set; }

        public Category Category { get; set; } = null!;

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        // Rule 4: stock can never go below zero. Anything that sells a product goes through here.
        public void ReduceStock(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be positive.");

            if (quantity > StockQuantity)
                throw new InvalidOperationException($"Only {StockQuantity} left of {Name}.");

            StockQuantity -= quantity;
        }

        // Used when an order is cancelled
        public void RestoreStock(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be positive.");

            StockQuantity += quantity;
        }
    }
}
