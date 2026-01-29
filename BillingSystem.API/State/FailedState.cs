using BillingSystem.API.Models;

namespace BillingSystem.API.State;

public class FailedState : IInvoiceState
{
    public InvoiceStatus Status => InvoiceStatus.Failed;

    public async Task<bool> CanTransitionTo(InvoiceStatus targetStatus)
    {
        return await Task.FromResult(targetStatus == InvoiceStatus.Issued || 
                                   targetStatus == InvoiceStatus.Cancelled);
    }

    public async Task<InvoiceStateResult> IssueInvoice(Invoice invoice)
    {
        invoice.Status = InvoiceStatus.Issued;
        return await Task.FromResult(InvoiceStateResult.Successful("Failed invoice re-issued", InvoiceStatus.Issued));
    }

    public async Task<InvoiceStateResult> CancelInvoice(Invoice invoice)
    {
        invoice.Status = InvoiceStatus.Cancelled;
        return await Task.FromResult(InvoiceStateResult.Successful("Failed invoice cancelled", InvoiceStatus.Cancelled));
    }

    public async Task<InvoiceStateResult> MarkAsPaid(Invoice invoice)
    {
        return await Task.FromResult(InvoiceStateResult.Failed("Cannot mark failed invoice as paid directly. Re-issue and process payment."));
    }

    public async Task<InvoiceStateResult> MarkAsFailed(Invoice invoice)
    {
        return await Task.FromResult(InvoiceStateResult.Failed("Invoice is already in failed state."));
    }

    public async Task<InvoiceStateResult> ProcessPayment(Invoice invoice)
    {
        invoice.Status = InvoiceStatus.Pending;
        return await Task.FromResult(InvoiceStateResult.Successful("Payment re-initiated for failed invoice", InvoiceStatus.Pending));
    }
}
