using Dukkan.Domain.Models;
using Dukkan.Domain.Models.OrderModule;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Dukkan.Domain.Models.ProductModule
{
    public class Product : BaseClass
    {
        [Required]
        public string Name { get; set; }

        public string? Description { get; set; }

        [Required]
        public decimal Price { get; set; }

        [Required]
        public int StockQuantity { get; set; }

        [Required]
        public int CategoryId { get; set; }

        public Category Category { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}