using BillingSystem.API.Models;

namespace BillingSystem.API.Observers;

public interface IInvoiceObserver
{
    Task OnInvoiceStatusChanged(Invoice invoice, InvoiceStatus oldStatus, InvoiceStatus newStatus);
    Task OnInvoiceCreated(Invoice invoice);
    Task OnInvoicePaid(Invoice invoice, Payment payment);
    Task OnInvoiceOverdue(Invoice invoice);
}
