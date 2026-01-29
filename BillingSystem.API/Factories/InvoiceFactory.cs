using BillingSystem.API.Models;
using BillingSystem.API.DTOs;

namespace BillingSystem.API.Factories;

public class InvoiceFactory : IInvoiceFactory
{
    private int _invoiceCounter = 122; // Start from #123

    public Invoice CreateInvoice(CreateInvoiceRequest request)
    {
        return new Invoice
        {
            InvoiceNumber = GenerateInvoiceNumber(),
            CustomerName = request.CustomerName,
            CustomerEmail = request.CustomerEmail,
            Amount = request.Amount,
            DueDate = request.DueDate,
            Notes = request.Notes,
            Status = InvoiceStatus.Draft,
            Token = Guid.NewGuid().ToString(),
            CreatedAt = DateTime.UtcNow
        };
    }

    public Invoice CreateInvoiceFromTemplate(InvoiceTemplate template)
    {
        return new Invoice
        {
            InvoiceNumber = GenerateInvoiceNumber(),
            CustomerName = template.CustomerName,
            CustomerEmail = template.CustomerEmail,
            Amount = template.Amount,
            DueDate = DateTime.UtcNow.AddDays(template.DueDays),
            Notes = template.Notes,
            Status = InvoiceStatus.Draft,
            Token = Guid.NewGuid().ToString(),
            CreatedAt = DateTime.UtcNow
        };
    }

    public Invoice CreateRecurringInvoice(RecurringInvoiceTemplate template)
    {
        return new Invoice
        {
            InvoiceNumber = GenerateInvoiceNumber(),
            CustomerName = template.CustomerName,
            CustomerEmail = template.CustomerEmail,
            Amount = template.Amount,
            DueDate = DateTime.UtcNow.AddDays(template.DueDays),
            Notes = $"{template.Notes} (Recurring - {template.Frequency})",
            Status = InvoiceStatus.Draft,
            Token = Guid.NewGuid().ToString(),
            CreatedAt = DateTime.UtcNow
        };
    }

    public Payment CreatePaymentForInvoice(Invoice invoice, decimal amount)
    {
        return new Payment
        {
            InvoiceId = invoice.Id,
            Amount = amount,
            Status = PaymentStatus.Initiated,
            CreatedAt = DateTime.UtcNow,
            TransactionId = $"txn_{Guid.NewGuid():N}"
        };
    }

    private string GenerateInvoiceNumber()
    {
        _invoiceCounter++;
        return $"#{_invoiceCounter}";
    }
}

// Supporting classes for factory
public class InvoiceTemplate
{
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public int DueDays { get; set; } = 30;
    public string? Notes { get; set; }
}

public class RecurringInvoiceTemplate : InvoiceTemplate
{
    public string Frequency { get; set; } = "Monthly";
    public DateTime StartDate { get; set; } = DateTime.UtcNow;
    public DateTime? EndDate { get; set; }
}
