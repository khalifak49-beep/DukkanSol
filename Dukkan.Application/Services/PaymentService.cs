using Dukkan.Application.Common;
using Dukkan.Application.Dtos;
using Dukkan.Application.Interfaces;
using Dukkan.Application.Mappings;
using Dukkan.Domain.Enums;
using Dukkan.Domain.Models.PaymentModule;

namespace Dukkan.Application.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _payments;
        private readonly IOrderRepository _orders;

        public PaymentService(IPaymentRepository payments, IOrderRepository orders)
        {
            _payments = payments;
            _orders = orders;
        }

        public async Task<IReadOnlyList<PaymentDto>> GetAllAsync()
        {
            var list = await _payments.GetAllAsync();
            return list.Select(p => p.ToDto()).ToList();
        }

        public async Task<PaymentDto?> GetByIdAsync(int id)
        {
            var payment = await _payments.GetByIdAsync(id);
            return payment?.ToDto();
        }

        public async Task<Result<PaymentDto>> GetByOrderIdAsync(int orderId, string userId, bool isAdmin)
        {
            var order = await _orders.GetByIdAsync(orderId);
            if (order is null) return Error.NotFound($"Order {orderId} was not found.");

            if (!isAdmin && order.Customer.UserId != userId)
                return Error.Forbidden("This order belongs to another customer.");

            if (order.Payment is null) return Error.NotFound($"Order {orderId} has no payment yet.");

            return order.Payment.ToDto();
        }

        public async Task<Result<PaymentDto>> CreateAsync(CreatePaymentDto dto, string userId, bool isAdmin)
        {
            var order = await _orders.GetByIdAsync(dto.OrderId);
            if (order is null) return Error.NotFound($"Order {dto.OrderId} was not found.");

            if (!isAdmin && order.Customer.UserId != userId)
                return Error.Forbidden("You can only pay for your own orders.");

            // Rule 5: an order has exactly one payment record
            if (order.Payment is not null)
                return Error.Conflict($"Order {dto.OrderId} is already paid.");

            if (order.Status != OrderStatus.Pending)
                return Error.Validation($"Only Pending orders can be paid. This order is {order.Status}.");

            var payment = new Payment
            {
                OrderId = order.Id,
                Amount = order.TotalAmount,
                Method = dto.Method,
                PaidAt = DateTime.UtcNow
            };

            order.Status = OrderStatus.Paid;

            // Saves the payment and the order status change together
            await _payments.AddAsync(payment);
            await _payments.SaveChangesAsync();
            return payment.ToDto();
        }
    }
}
