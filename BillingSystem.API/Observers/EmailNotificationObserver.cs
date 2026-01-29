using BillingSystem.API.Models;

namespace BillingSystem.API.Observers;

public class EmailNotificationObserver : IInvoiceObserver
{
    private readonly ILogger<EmailNotificationObserver> _logger;

    public EmailNotificationObserver(ILogger<EmailNotificationObserver> logger)
    {
        _logger = logger;
    }

    public async Task OnInvoiceStatusChanged(Invoice invoice, InvoiceStatus oldStatus, InvoiceStatus newStatus)
    {
        _logger.LogInformation($"Invoice {invoice.InvoiceNumber} status changed from {oldStatus} to {newStatus}");
        
        // Send email notification based on status change
        switch (newStatus)
        {
            case InvoiceStatus.Issued:
                await SendInvoiceIssuedEmail(invoice);
                break;
            case InvoiceStatus.Paid:
                await SendPaymentConfirmationEmail(invoice);
                break;
            case InvoiceStatus.Cancelled:
                await SendInvoiceCancelledEmail(invoice);
                break;
        }
    }

    public async Task OnInvoiceCreated(Invoice invoice)
    {
        _logger.LogInformation($"New invoice created: {invoice.InvoiceNumber}");
        // Send notification to admin about new invoice creation
    }

    public async Task OnInvoicePaid(Invoice invoice, Payment payment)
    {
        _logger.LogInformation($"Invoice {invoice.InvoiceNumber} paid with amount {payment.Amount}");
        await SendPaymentConfirmationEmail(invoice);
    }

    public async Task OnInvoiceOverdue(Invoice invoice)
    {
        _logger.LogInformation($"Invoice {invoice.InvoiceNumber} is overdue");
        await SendOverdueReminderEmail(invoice);
    }

    private async Task SendInvoiceIssuedEmail(Invoice invoice)
    {
        // TODO: Implement email sending logic
        _logger.LogInformation($"Sending invoice issued email to {invoice.CustomerEmail} for {invoice.InvoiceNumber}");
        await Task.CompletedTask;
    }

    private async Task SendPaymentConfirmationEmail(Invoice invoice)
    {
        // TODO: Implement email sending logic
        _logger.LogInformation($"Sending payment confirmation email to {invoice.CustomerEmail} for {invoice.InvoiceNumber}");
        await Task.CompletedTask;
    }

    private async Task SendInvoiceCancelledEmail(Invoice invoice)
    {
        // TODO: Implement email sending logic
        _logger.LogInformation($"Sending invoice cancelled email to {invoice.CustomerEmail} for {invoice.InvoiceNumber}");
        await Task.CompletedTask;
    }

    private async Task SendOverdueReminderEmail(Invoice invoice)
    {
        // TODO: Implement email sending logic
        _logger.LogInformation($"Sending overdue reminder email to {invoice.CustomerEmail} for {invoice.InvoiceNumber}");
        await Task.CompletedTask;
    }
}
