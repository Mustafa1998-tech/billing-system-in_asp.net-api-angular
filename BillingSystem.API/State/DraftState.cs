using BillingSystem.API.Models;

namespace BillingSystem.API.State;

public class DraftState : IInvoiceState
{
    public InvoiceStatus Status => InvoiceStatus.Draft;

    public async Task<bool> CanTransitionTo(InvoiceStatus targetStatus)
    {
        return await Task.FromResult(targetStatus == InvoiceStatus.Issued || 
                                   targetStatus == InvoiceStatus.Cancelled);
    }

    public async Task<InvoiceStateResult> IssueInvoice(Invoice invoice)
    {
        invoice.Status = InvoiceStatus.Issued;
        return await Task.FromResult(InvoiceStateResult.Successful("Invoice issued successfully", InvoiceStatus.Issued));
    }

    public async Task<InvoiceStateResult> CancelInvoice(Invoice invoice)
    {
        invoice.Status = InvoiceStatus.Cancelled;
        return await Task.FromResult(InvoiceStateResult.Successful("Draft invoice cancelled", InvoiceStatus.Cancelled));
    }

    public async Task<InvoiceStateResult> MarkAsPaid(Invoice invoice)
    {
        return await Task.FromResult(InvoiceStateResult.Failed("Cannot mark draft invoice as paid. Issue the invoice first."));
    }

    public async Task<InvoiceStateResult> MarkAsFailed(Invoice invoice)
    {
        return await Task.FromResult(InvoiceStateResult.Failed("Cannot mark draft invoice as failed. Issue the invoice first."));
    }

    public async Task<InvoiceStateResult> ProcessPayment(Invoice invoice)
    {
        return await Task.FromResult(InvoiceStateResult.Failed("Cannot process payment for draft invoice. Issue the invoice first."));
    }
}
