using Dukkan.Domain.Enums;
using Dukkan.Domain.Models;
using Dukkan.Domain.Models.PaymentModule;
using Dukkan.Domain.Models.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Dukkan.Domain.Models.OrderModule
{
    public class Order : BaseClass
    {
        [Required]
        public DateTime OrderDate { get; set; }

        [Required]
        public OrderStatus Status { get; set; }

        [Required]
        public decimal TotalAmount { get; set; }

        [Required]
        public int CustomerId { get; set; }

        public Customer Customer { get; set; }

        public Payment Payment { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; }= new List<OrderItem>();
    }
}