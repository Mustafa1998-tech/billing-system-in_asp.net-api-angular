using BillingSystem.API.Models;

namespace BillingSystem.API.Strategies;

public class PaymentResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? TransactionId { get; set; }
    public string? PaymentIntentId { get; set; }
    public string? ClientSecret { get; set; }
    public PaymentStatus Status { get; set; }
    public DateTime? CompletedAt { get; set; }
    public Dictionary<string, object> Metadata { get; set; } = new();
    
    public static PaymentResult Successful(string message, string transactionId, PaymentStatus status = PaymentStatus.Succeeded)
    {
        return new PaymentResult
        {
            Success = true,
            Message = message,
            TransactionId = transactionId,
            Status = status,
            CompletedAt = DateTime.UtcNow
        };
    }
    
    public static PaymentResult Failed(string message, PaymentStatus status = PaymentStatus.Failed)
    {
        return new PaymentResult
        {
            Success = false,
            Message = message,
            Status = status
        };
    }
    
    public static PaymentResult Pending(string message, string paymentIntentId, string clientSecret)
    {
        return new PaymentResult
        {
            Success = true,
            Message = message,
            PaymentIntentId = paymentIntentId,
            ClientSecret = clientSecret,
            Status = PaymentStatus.Initiated
        };
    }
}
