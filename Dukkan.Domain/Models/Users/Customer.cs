using Dukkan.Domain.Models.OrderModule;

namespace Dukkan.Domain.Models.Users
{
    public class Customer : BaseClass
    {
        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        // Optional: a customer can register without them
        public string? PhoneNumber { get; set; }

        public string? Address { get; set; }

        // The Id of the login (AppUser) that owns this customer.
        // A plain string, because Domain cannot see Identity (Infrastructure).
        public string? UserId { get; set; }

        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
