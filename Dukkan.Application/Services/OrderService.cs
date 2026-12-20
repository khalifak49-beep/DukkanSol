using Dukkan.Application.Common;
using Dukkan.Application.Dtos;
using Dukkan.Application.Interfaces;
using Dukkan.Application.Mappings;
using Dukkan.Domain.Enums;
using Dukkan.Domain.Models.OrderModule;

namespace Dukkan.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orders;
        private readonly ICustomerRepository _customers;
        private readonly IProductRepository _products;

        // Rule 7: Pending -> Paid -> Shipped -> Delivered (or Cancelled).
        // Pending -> Paid happens only by creating a payment (PaymentService).
        private static readonly Dictionary<OrderStatus, OrderStatus[]> AllowedTransitions = new()
        {
            [OrderStatus.Pending] = new[] { OrderStatus.Cancelled },
            [OrderStatus.Paid] = new[] { OrderStatus.Shipped },
            [OrderStatus.Shipped] = new[] { OrderStatus.Delivered },
            [OrderStatus.Delivered] = Array.Empty<OrderStatus>(),
            [OrderStatus.Cancelled] = Array.Empty<OrderStatus>()
        };

        public OrderService(IOrderRepository orders, ICustomerRepository customers, IProductRepository products)
        {
            _orders = orders;
            _customers = customers;
            _products = products;
        }

        public async Task<IReadOnlyList<OrderDto>> GetAllAsync()
        {
            var list = await _orders.GetAllAsync();
            return list.Select(o => o.ToDto()).ToList();
        }

        public async Task<Result<IReadOnlyList<OrderDto>>> GetByCustomerIdAsync(int customerId)
        {
            if (!await _customers.ExistsAsync(customerId))
                return Error.NotFound($"Customer {customerId} was not found.");

            var list = await _orders.GetByCustomerIdAsync(customerId);
            return list.Select(o => o.ToDto()).ToList();
        }

        public async Task<Result<IReadOnlyList<OrderDto>>> GetMineAsync(string userId)
        {
            var customer = await _customers.GetByUserIdAsync(userId);
            if (customer is null) return Error.NotFound("No customer profile is linked to this account.");

            var list = await _orders.GetByCustomerIdAsync(customer.Id);
            return list.Select(o => o.ToDto()).ToList();
        }

        public async Task<Result<OrderDto>> GetByIdAsync(int id, string userId, bool isAdmin)
        {
            var order = await _orders.GetByIdAsync(id);
            if (order is null) return Error.NotFound($"Order {id} was not found.");

            // A customer may only see their own orders
            if (!isAdmin && order.Customer.UserId != userId)
                return Error.Forbidden("This order belongs to another customer.");

            return order.ToDto();
        }

        public async Task<Result<OrderDto>> CreateAsync(string userId, CreateOrderDto dto)
        {
            var customer = await _customers.GetByUserIdAsync(userId);
            if (customer is null) return Error.NotFound("No customer profile is linked to this account.");

            // If the same product is sent twice, add the quantities together
            var requested = dto.Items
                .GroupBy(i => i.ProductId)
                .Select(g => new { ProductId = g.Key, Quantity = g.Sum(i => i.Quantity) });

            var order = new Order { CustomerId = customer.Id };

            foreach (var item in requested)
            {
                var product = await _products.GetByIdAsync(item.ProductId);
                if (product is null)
                    return Error.NotFound($"Product {item.ProductId} was not found.");

                // Checked here for a friendly message; ReduceStock below still guards rule 4
                if (product.StockQuantity < item.Quantity)
                    return Error.Validation(
                        $"Not enough stock for '{product.Name}'. Available: {product.StockQuantity}, requested: {item.Quantity}.");

                // Rule 3: copy the price now, so later price changes don't touch this order
                order.OrderItems.Add(new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price
                });

                product.ReduceStock(item.Quantity);
            }

            order.CalculateTotal();

            // One SaveChanges saves the order, its items and the stock changes together
            await _orders.AddAsync(order);
            await _orders.SaveChangesAsync();

            var saved = await _orders.GetByIdAsync(order.Id);
            return saved!.ToDto();
        }

        public async Task<Result> UpdateStatusAsync(int id, UpdateOrderStatusDto dto)
        {
            var order = await _orders.GetByIdAsync(id);
            if (order is null) return Error.NotFound($"Order {id} was not found.");

            if (order.Status == dto.Status) return Result.Success();

            if (dto.Status == OrderStatus.Paid)
                return Error.Validation("An order becomes Paid by creating a payment (POST /api/payments).");

            if (!AllowedTransitions[order.Status].Contains(dto.Status))
                return Error.Validation($"Cannot change order status from {order.Status} to {dto.Status}.");

            // Cancelling puts the items back in stock
            if (dto.Status == OrderStatus.Cancelled)
            {
                foreach (var item in order.OrderItems)
                    item.Product.RestoreStock(item.Quantity);
            }

            order.Status = dto.Status;
            await _orders.SaveChangesAsync();
            return Result.Success();
        }
    }
}
