using BillingSystem.API.Models;
using BillingSystem.API.DTOs;
using BillingSystem.API.Repositories;

namespace BillingSystem.API.Strategies;

public class PaymentProcessor
{
    private readonly IPaymentStrategyFactory _strategyFactory;
    private readonly IUnitOfWork _unitOfWork;
    private readonly Observers.InvoiceSubject _invoiceSubject;
    private readonly ILogger<PaymentProcessor> _logger;

    public PaymentProcessor(
        IPaymentStrategyFactory strategyFactory,
        IUnitOfWork unitOfWork,
        Observers.InvoiceSubject invoiceSubject,
        ILogger<PaymentProcessor> logger)
    {
        _strategyFactory = strategyFactory;
        _unitOfWork = unitOfWork;
        _invoiceSubject = invoiceSubject;
        _logger = logger;
    }

    public async Task<PaymentResult> ProcessPaymentAsync(Invoice invoice, PaymentRequest request)
    {
        _logger.LogInformation($"Processing payment for invoice {invoice.InvoiceNumber} using method: {request.PaymentMethod ?? "Mock"}");

        try
        {
            // Get the appropriate payment strategy
            var strategy = _strategyFactory.GetStrategy(request.PaymentMethod ?? "Mock");

            // Validate the payment request
            if (!await strategy.ValidatePaymentRequestAsync(invoice, request))
            {
                return PaymentResult.Failed("Invalid payment request", PaymentStatus.Failed);
            }

            // Begin transaction
            await _unitOfWork.BeginTransactionAsync();

            // Create payment record
            var payment = new Payment
            {
                InvoiceId = invoice.Id,
                Amount = request.Amount,
                Status = PaymentStatus.Initiated,
                CreatedAt = DateTime.UtcNow,
                TransactionId = $"pending_{Guid.NewGuid():N}"
            };

            await _unitOfWork.Payments.AddAsync(payment);
            await _unitOfWork.CompleteAsync();

            // Process payment using the strategy
            var result = await strategy.ProcessPaymentAsync(invoice, request);

            if (result.Success)
            {
                // Update payment record
                payment.Status = result.Status;
                payment.TransactionId = result.TransactionId;
                payment.CompletedAt = result.CompletedAt;
                _unitOfWork.Payments.Update(payment);

                // Update invoice status if payment succeeded
                if (result.Status == PaymentStatus.Succeeded)
                {
                    invoice.Status = InvoiceStatus.Paid;
                    invoice.PaidAt = DateTime.UtcNow;
                    _unitOfWork.Invoices.Update(invoice);

                    // Notify observers
                    await _invoiceSubject.NotifyInvoicePaidAsync(invoice, payment);
                }

                await _unitOfWork.CommitTransactionAsync();
                _logger.LogInformation($"Payment processed successfully for invoice {invoice.InvoiceNumber}");
            }
            else
            {
                // Update payment status to failed
                payment.Status = PaymentStatus.Failed;
                payment.CompletedAt = DateTime.UtcNow;
                _unitOfWork.Payments.Update(payment);

                await _unitOfWork.CommitTransactionAsync();
                _logger.LogWarning($"Payment failed for invoice {invoice.InvoiceNumber}: {result.Message}");
            }

            return result;
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync();
            _logger.LogError(ex, $"Error processing payment for invoice {invoice.InvoiceNumber}");
            return PaymentResult.Failed($"Payment processing error: {ex.Message}", PaymentStatus.Failed);
        }
    }

    public async Task<PaymentIntentResponse?> CreatePaymentIntentAsync(Invoice invoice, string paymentMethod = "Mock")
    {
        _logger.LogInformation($"Creating payment intent for invoice {invoice.InvoiceNumber} using method: {paymentMethod}");

        try
        {
            var strategy = _strategyFactory.GetStrategy(paymentMethod);
            return await strategy.CreatePaymentIntentAsync(invoice);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error creating payment intent for invoice {invoice.InvoiceNumber}");
            return null;
        }
    }

    public async Task<PaymentResult> RefundPaymentAsync(int paymentId, decimal amount)
    {
        _logger.LogInformation($"Processing refund for payment ID: {paymentId}, amount: {amount:C}");

        try
        {
            var payment = await _unitOfWork.Payments.GetByIdAsync(paymentId);
            if (payment == null)
            {
                return PaymentResult.Failed("Payment not found", PaymentStatus.Failed);
            }

            if (payment.Status != PaymentStatus.Succeeded)
            {
                return PaymentResult.Failed("Cannot refund non-successful payment", PaymentStatus.Failed);
            }

            // Get the strategy based on payment method (for now, use Mock)
            var strategy = _strategyFactory.GetStrategy("Mock");

            await _unitOfWork.BeginTransactionAsync();

            var result = await strategy.RefundPaymentAsync(payment, amount);

            if (result.Success)
            {
                // Create refund record
                var refundPayment = new Payment
                {
                    InvoiceId = payment.InvoiceId,
                    Amount = -amount, // Negative amount for refund
                    Status = PaymentStatus.Succeeded,
                    TransactionId = result.TransactionId,
                    CreatedAt = DateTime.UtcNow,
                    CompletedAt = DateTime.UtcNow
                };

                await _unitOfWork.Payments.AddAsync(refundPayment);
                await _unitOfWork.CommitTransactionAsync();

                _logger.LogInformation($"Refund processed successfully for payment ID: {paymentId}");
            }
            else
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogWarning($"Refund failed for payment ID: {paymentId}: {result.Message}");
            }

            return result;
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync();
            _logger.LogError(ex, $"Error processing refund for payment ID: {paymentId}");
            return PaymentResult.Failed($"Refund processing error: {ex.Message}", PaymentStatus.Failed);
        }
    }
}
