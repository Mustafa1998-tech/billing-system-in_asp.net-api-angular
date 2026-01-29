using BillingSystem.API.Models;

namespace BillingSystem.API.DTOs;

// Auth DTOs
public record LoginRequest(string Email, string Password);
public record LoginResponse(string Token, UserDto User);
public record UserDto(int Id, string Email, string Name, string Role);

// Invoice DTOs
public record CreateInvoiceRequest(
    string CustomerName,
    string CustomerEmail,
    decimal Amount,
    DateTime DueDate,
    string? Notes
);

public record InvoiceStatsDto(
    decimal TotalRevenue,
    int UnpaidCount,
    int PendingCount,
    int FailedCount
);

public record RevenueChartDto(
    List<string> Labels,
    List<decimal> Values
);

public record InvoiceSummaryDto(
    int Id,
    string InvoiceNumber,
    string CustomerName,
    string CustomerEmail,
    decimal Amount,
    InvoiceStatus Status,
    DateTime DueDate,
    DateTime CreatedAt,
    DateTime? PaidAt,
    int? DaysOverdue
);

// Payment DTOs
public record PaymentRequest(
    string InvoiceToken,
    decimal Amount,
    string? PaymentMethod,
    Dictionary<string, string>? Metadata
);

public record PaymentIntentRequest(string InvoiceToken);
public record PaymentIntentResponse(
    string PaymentIntentId,
    string ClientSecret,
    decimal Amount
);

public record MockPaymentRequest(string InvoiceToken);
