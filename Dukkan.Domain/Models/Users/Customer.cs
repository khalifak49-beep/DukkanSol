using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Dukkan.Domain.Models;
using Dukkan.Domain.Models.OrderModule;

namespace Dukkan.Domain.Models.Users
{
    public class Customer : BaseClass
    {
        [Required]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string PhoneNumber { get; set; }

        public ICollection<Order> Orders { get; set; }
            = new List<Order>();
    }
}