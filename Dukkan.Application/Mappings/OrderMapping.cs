using Dukkan.Application.Dtos;
using Dukkan.Domain.Models.OrderModule;

namespace Dukkan.Application.Mappings
{
    public static class OrderMapping
    {
        public static OrderDto ToDto(this Order o)
        {
            return new OrderDto(
                o.Id,
                o.OrderDate,
                o.Status.ToString(),
                o.TotalAmount,
                o.CustomerId,
                o.Customer.FullName,
                o.OrderItems.Select(i => i.ToDto()).ToList(),
                o.Payment?.ToDto());
        }

        public static OrderItemDto ToDto(this OrderItem i)
        {
            return new OrderItemDto(
                i.Id,
                i.ProductId,
                i.Product.Name,
                i.Quantity,
                i.UnitPrice);
        }
    }
}
