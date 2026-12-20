using System.ComponentModel.DataAnnotations;
using Dukkan.Domain.Enums;

namespace Dukkan.Application.Dtos
{
    public record PaymentDto(
        int Id,
        int OrderId,
        decimal Amount,
        string Method,
        DateTime PaidAt
    );

    // Amount comes from the order total and PaidAt from the server clock.
    // Method in JSON: "CashOnDelivery", "Card" or "BankTransfer"
    public record CreatePaymentDto(
        [Range(1, int.MaxValue, ErrorMessage = "OrderId is required.")] int OrderId,
        [EnumDataType(typeof(PaymentMethod))] PaymentMethod Method
    );
}
