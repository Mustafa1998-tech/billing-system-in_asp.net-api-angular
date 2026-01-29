namespace BillingSystem.API.DTOs;

public record InvoiceResponseDto(
    int Id,
    string InvoiceNumber,
    string CustomerName,
    string CustomerEmail,
    decimal Amount,
    string Status,
    DateTime DueDate,
    DateTime CreatedAt,
    DateTime? PaidAt,
    string? Notes,
    string Token,
    List<PaymentDto> Payments
);

public record PaymentDto(
    int Id,
    decimal Amount,
    string Status,
    DateTime CreatedAt,
    string? PaymentMethod
);
