using BillingSystem.API.Models;
using BillingSystem.API.DTOs;

namespace BillingSystem.API.Strategies;

public class MockPaymentStrategy : IPaymentStrategy
{
    public string Name => "Mock Payment";

    public async Task<PaymentResult> ProcessPaymentAsync(Invoice invoice, PaymentRequest request)
    {
        // Simulate payment processing delay
        await Task.Delay(1000);

        // Simulate 90% success rate
        if (DateTime.UtcNow.Millisecond % 10 == 0)
        {
            return PaymentResult.Failed("Mock payment failed", PaymentStatus.Failed);
        }

        var transactionId = $"mock_txn_{Guid.NewGuid():N}";
        return PaymentResult.Successful("Mock payment processed successfully", transactionId, PaymentStatus.Succeeded);
    }

    public async Task<PaymentResult> RefundPaymentAsync(Payment payment, decimal amount)
    {
        await Task.Delay(500);
        
        var refundId = $"mock_refund_{Guid.NewGuid():N}";
        return PaymentResult.Successful($"Mock refund of {amount:C} processed", refundId, PaymentStatus.Succeeded);
    }

    public async Task<bool> ValidatePaymentRequestAsync(Invoice invoice, PaymentRequest request)
    {
        await Task.CompletedTask;
        
        // Basic validation
        if (invoice.Status == InvoiceStatus.Paid)
            return false;
            
        if (request.Amount != invoice.Amount)
            return false;
            
        if (invoice.Status != InvoiceStatus.Issued && invoice.Status != InvoiceStatus.Pending)
            return false;

        return true;
    }

    public async Task<PaymentIntentResponse?> CreatePaymentIntentAsync(Invoice invoice)
    {
        await Task.Delay(100);
        
        var paymentIntentId = $"mock_pi_{Guid.NewGuid():N}";
        var clientSecret = $"mock_secret_{Guid.NewGuid():N}";
        
        return new PaymentIntentResponse(paymentIntentId, clientSecret, invoice.Amount);
    }
}
