using BillingSystem.API.Models;

namespace BillingSystem.API.State;

public class PaidState : IInvoiceState
{
    public InvoiceStatus Status => InvoiceStatus.Paid;

    public async Task<bool> CanTransitionTo(InvoiceStatus targetStatus)
    {
        return await Task.FromResult(false); // Paid is a terminal state
    }

    public async Task<InvoiceStateResult> IssueInvoice(Invoice invoice)
    {
        return await Task.FromResult(InvoiceStateResult.Failed("Cannot issue paid invoice."));
    }

    public async Task<InvoiceStateResult> CancelInvoice(Invoice invoice)
    {
        return await Task.FromResult(InvoiceStateResult.Failed("Cannot cancel paid invoice."));
    }

    public async Task<InvoiceStateResult> MarkAsPaid(Invoice invoice)
    {
        return await Task.FromResult(InvoiceStateResult.Failed("Invoice is already paid."));
    }

    public async Task<InvoiceStateResult> MarkAsFailed(Invoice invoice)
    {
        return await Task.FromResult(InvoiceStateResult.Failed("Cannot mark paid invoice as failed."));
    }

    public async Task<InvoiceStateResult> ProcessPayment(Invoice invoice)
    {
        return await Task.FromResult(InvoiceStateResult.Failed("Cannot process payment for paid invoice."));
    }
}
