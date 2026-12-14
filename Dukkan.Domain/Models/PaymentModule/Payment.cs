using Dukkan.Domain.Models;
using Dukkan.Domain.Models.OrderModule;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Dukkan.Domain.Models.PaymentModule
{
    public class Payment : BaseClass
    {
        [Required]
        public decimal Amount { get; set; }

        [Required]
        public string Method { get; set; }

        [Required]
        public DateTime PaidAt { get; set; }

        [Required]
        public int OrderId { get; set; }

        public Order Order { get; set; }
    }
}