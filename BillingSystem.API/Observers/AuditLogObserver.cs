using BillingSystem.API.Models;

namespace BillingSystem.API.Observers;

public class AuditLogObserver : IInvoiceObserver
{
    private readonly ILogger<AuditLogObserver> _logger;

    public AuditLogObserver(ILogger<AuditLogObserver> logger)
    {
        _logger = logger;
    }

    public async Task OnInvoiceStatusChanged(Invoice invoice, InvoiceStatus oldStatus, InvoiceStatus newStatus)
    {
        var auditMessage = $"AUDIT: Invoice {invoice.InvoiceNumber} status changed from {oldStatus} to {newStatus} at {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}";
        _logger.LogInformation(auditMessage);
        await Task.CompletedTask;
    }

    public async Task OnInvoiceCreated(Invoice invoice)
    {
        var auditMessage = $"AUDIT: Invoice {invoice.InvoiceNumber} created for {invoice.CustomerEmail} with amount {invoice.Amount:C} at {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}";
        _logger.LogInformation(auditMessage);
        await Task.CompletedTask;
    }

    public async Task OnInvoicePaid(Invoice invoice, Payment payment)
    {
        var auditMessage = $"AUDIT: Invoice {invoice.InvoiceNumber} paid with amount {payment.Amount:C} via transaction {payment.TransactionId} at {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}";
        _logger.LogInformation(auditMessage);
        await Task.CompletedTask;
    }

    public async Task OnInvoiceOverdue(Invoice invoice)
    {
        var auditMessage = $"AUDIT: Invoice {invoice.InvoiceNumber} marked as overdue. Due date was {invoice.DueDate:yyyy-MM-dd} at {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}";
        _logger.LogWarning(auditMessage);
        await Task.CompletedTask;
    }
}
