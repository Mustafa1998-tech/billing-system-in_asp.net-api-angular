using BillingSystem.API.Models;

namespace BillingSystem.API.State;

public class IssuedState : IInvoiceState
{
    public InvoiceStatus Status => InvoiceStatus.Issued;

    public async Task<bool> CanTransitionTo(InvoiceStatus targetStatus)
    {
        return await Task.FromResult(targetStatus == InvoiceStatus.Pending ||
                                   targetStatus == InvoiceStatus.Cancelled);
    }

    public async Task<InvoiceStateResult> IssueInvoice(Invoice invoice)
    {
        return await Task.FromResult(InvoiceStateResult.Failed("Invoice is already issued."));
    }

    public async Task<InvoiceStateResult> CancelInvoice(Invoice invoice)
    {
        invoice.Status = InvoiceStatus.Cancelled;
        return await Task.FromResult(InvoiceStateResult.Successful("Issued invoice cancelled", InvoiceStatus.Cancelled));
    }

    public async Task<InvoiceStateResult> MarkAsPaid(Invoice invoice)
    {
        return await Task.FromResult(InvoiceStateResult.Failed("Cannot mark issued invoice as paid directly. Process payment first."));
    }

    public async Task<InvoiceStateResult> MarkAsFailed(Invoice invoice)
    {
        return await Task.FromResult(InvoiceStateResult.Failed("Cannot mark issued invoice as failed directly. Process payment first."));
    }

    public async Task<InvoiceStateResult> ProcessPayment(Invoice invoice)
    {
        invoice.Status = InvoiceStatus.Pending;
        return await Task.FromResult(InvoiceStateResult.Successful("Payment initiated for issued invoice", InvoiceStatus.Pending));
    }
}
