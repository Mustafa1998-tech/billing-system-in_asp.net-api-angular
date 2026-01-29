namespace BillingSystem.API.Models;

public class Payment
{
    public int Id { get; set; }
    public int InvoiceId { get; set; }
    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Initiated;
    public string? TransactionId { get; set; }
    public string? GatewayResponse { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
    
    // Navigation
    public Invoice Invoice { get; set; } = null!;
}

public enum PaymentStatus
{
    Initiated,
    Processing,
    Succeeded,
    Failed,
    Refunded
}
