using BillingSystem.API.Models;
using BillingSystem.API.DTOs;

namespace BillingSystem.API.Strategies;

public interface IPaymentStrategy
{
    string Name { get; }
    Task<PaymentResult> ProcessPaymentAsync(Invoice invoice, PaymentRequest request);
    Task<PaymentResult> RefundPaymentAsync(Payment payment, decimal amount);
    Task<bool> ValidatePaymentRequestAsync(Invoice invoice, PaymentRequest request);
    Task<PaymentIntentResponse?> CreatePaymentIntentAsync(Invoice invoice);
}
