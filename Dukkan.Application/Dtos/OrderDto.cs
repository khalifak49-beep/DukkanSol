using System.ComponentModel.DataAnnotations;
using Dukkan.Domain.Enums;

namespace Dukkan.Application.Dtos
{
    public record OrderDto(
        int Id,
        DateTime OrderDate,
        string Status,
        decimal TotalAmount,
        int CustomerId,
        string CustomerName,
        IReadOnlyList<OrderItemDto> Items,
        PaymentDto? Payment
    );

    public record OrderItemDto(
        int Id,
        int ProductId,
        string ProductName,
        int Quantity,
        decimal UnitPrice
    )
    {
        public decimal SubTotal => Quantity * UnitPrice;
    }

    // The client sends only what to buy.
    // The customer comes from the login token; OrderDate, Status, UnitPrice and TotalAmount are set by the server.
    public record CreateOrderDto(
        [Required, MinLength(1, ErrorMessage = "An order needs at least one item.")] List<CreateOrderItemDto> Items
    );

    public record CreateOrderItemDto(
        [Range(1, int.MaxValue, ErrorMessage = "ProductId is required.")] int ProductId,
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")] int Quantity
    );

    public record UpdateOrderStatusDto(
        [EnumDataType(typeof(OrderStatus))] OrderStatus Status
    );
}
