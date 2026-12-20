namespace Dukkan.Domain.Models.ProductModule
{
    public class Category : BaseClass
    {
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
