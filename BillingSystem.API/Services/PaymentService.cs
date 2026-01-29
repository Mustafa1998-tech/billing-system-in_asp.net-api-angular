using Microsoft.EntityFrameworkCore;
using BillingSystem.API.Models;
using BillingSystem.API.DTOs;

namespace BillingSystem.API.Services;

public interface IPaymentService
{
    Task<PaymentIntentResponse?> CreatePaymentIntentAsync(PaymentIntentRequest request);
    Task<List<Payment>> GetPaymentsByInvoiceIdAsync(int invoiceId);
    Task<bool> ProcessMockPaymentAsync(string invoiceToken);
}

public class PaymentService : IPaymentService
{
    private readonly Data.ApplicationDbContext _context;

    public PaymentService(Data.ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PaymentIntentResponse?> CreatePaymentIntentAsync(PaymentIntentRequest request)
    {
        var invoice = await _context.Invoices
            .FirstOrDefaultAsync(i => i.Token == request.InvoiceToken);

        if (invoice == null || invoice.Status == InvoiceStatus.Paid)
        {
            return null;
        }

        // Create payment record
        var payment = new Payment
        {
            InvoiceId = invoice.Id,
            Amount = invoice.Amount,
            Status = PaymentStatus.Initiated
        };

        _context.Payments.Add(payment);

        // Update invoice status to Pending
        invoice.Status = InvoiceStatus.Pending;

        await _context.SaveChangesAsync();

        // In real app, call Stripe API here
        var paymentIntentId = $"pi_{Guid.NewGuid():N}";
        var clientSecret = $"pi_{Guid.NewGuid():N}_secret";

        return new PaymentIntentResponse(paymentIntentId, clientSecret, invoice.Amount);
    }

    public async Task<List<Payment>> GetPaymentsByInvoiceIdAsync(int invoiceId)
    {
        return await _context.Payments
            .Where(p => p.InvoiceId == invoiceId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<bool> ProcessMockPaymentAsync(string invoiceToken)
    {
        var invoice = await _context.Invoices
            .Include(i => i.Payments)
            .FirstOrDefaultAsync(i => i.Token == invoiceToken);

        if (invoice == null)
        {
            return false;
        }

        // Find the latest payment
        var payment = invoice.Payments
            .OrderByDescending(p => p.CreatedAt)
            .FirstOrDefault();

        if (payment == null)
        {
            // Create new payment
            payment = new Payment
            {
                InvoiceId = invoice.Id,
                Amount = invoice.Amount,
                Status = PaymentStatus.Initiated
            };
            _context.Payments.Add(payment);
        }

        // Simulate successful payment
        payment.Status = PaymentStatus.Succeeded;
        payment.TransactionId = $"txn_{Guid.NewGuid():N}";
        payment.CompletedAt = DateTime.UtcNow;

        // Update invoice
        invoice.Status = InvoiceStatus.Paid;
        invoice.PaidAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }
}
