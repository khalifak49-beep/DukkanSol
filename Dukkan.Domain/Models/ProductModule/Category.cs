using System.ComponentModel.DataAnnotations;
using Dukkan.Domain.Models;

namespace Dukkan.Domain.Models.ProductModule
{
    public class Category : BaseClass
    {
        [Required]
        public string Name { get; set; }

        public string? Description { get; set; }

        public ICollection<Product> Products { get; set; }
    }
}