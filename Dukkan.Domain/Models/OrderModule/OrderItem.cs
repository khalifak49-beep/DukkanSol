using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Dukkan.Domain.Models;
using Dukkan.Domain.Models.ProductModule;

namespace Dukkan.Domain.Models.OrderModule
{
    public class OrderItem : BaseClass
    {
        [Required]
        public int Quantity { get; set; }

        [Required]
        public decimal UnitPrice { get; set; }

        [Required]
        public int OrderId { get; set; }

        public Order Order { get; set; }

        [Required]
        public int ProductId { get; set; }

        public Product Product { get; set; }
    }
}