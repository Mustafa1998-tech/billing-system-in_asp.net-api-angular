using BillingSystem.API.Models;

namespace BillingSystem.API.State;

public class PendingState : IInvoiceState
{
    public InvoiceStatus Status => InvoiceStatus.Pending;

    public async Task<bool> CanTransitionTo(InvoiceStatus targetStatus)
    {
        return await Task.FromResult(targetStatus == InvoiceStatus.Paid ||
                                   targetStatus == InvoiceStatus.Failed ||
                                   targetStatus == InvoiceStatus.Cancelled);
    }

    public async Task<InvoiceStateResult> IssueInvoice(Invoice invoice)
    {
        return await Task.FromResult(InvoiceStateResult.Failed("Cannot issue invoice with pending payment."));
    }

    public async Task<InvoiceStateResult> CancelInvoice(Invoice invoice)
    {
        invoice.Status = InvoiceStatus.Cancelled;
        return await Task.FromResult(InvoiceStateResult.Successful("Pending invoice cancelled", InvoiceStatus.Cancelled));
    }

    public async Task<InvoiceStateResult> MarkAsPaid(Invoice invoice)
    {
        invoice.Status = InvoiceStatus.Paid;
        invoice.PaidAt = DateTime.UtcNow;
        return await Task.FromResult(InvoiceStateResult.Successful("Payment completed successfully", InvoiceStatus.Paid));
    }

    public async Task<InvoiceStateResult> MarkAsFailed(Invoice invoice)
    {
        invoice.Status = InvoiceStatus.Failed;
        return await Task.FromResult(InvoiceStateResult.Successful("Payment failed", InvoiceStatus.Failed));
    }

    public async Task<InvoiceStateResult> ProcessPayment(Invoice invoice)
    {
        return await Task.FromResult(InvoiceStateResult.Failed("Payment is already processing for this invoice."));
    }
}
