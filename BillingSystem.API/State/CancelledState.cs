using BillingSystem.API.Models;

namespace BillingSystem.API.State;

public class CancelledState : IInvoiceState
{
    public InvoiceStatus Status => InvoiceStatus.Cancelled;

    public async Task<bool> CanTransitionTo(InvoiceStatus targetStatus)
    {
        return await Task.FromResult(false); // Cancelled is a terminal state
    }

    public async Task<InvoiceStateResult> IssueInvoice(Invoice invoice)
    {
        return await Task.FromResult(InvoiceStateResult.Failed("Cannot issue cancelled invoice."));
    }

    public async Task<InvoiceStateResult> CancelInvoice(Invoice invoice)
    {
        return await Task.FromResult(InvoiceStateResult.Failed("Invoice is already cancelled."));
    }

    public async Task<InvoiceStateResult> MarkAsPaid(Invoice invoice)
    {
        return await Task.FromResult(InvoiceStateResult.Failed("Cannot mark cancelled invoice as paid."));
    }

    public async Task<InvoiceStateResult> MarkAsFailed(Invoice invoice)
    {
        return await Task.FromResult(InvoiceStateResult.Failed("Cannot mark cancelled invoice as failed."));
    }

    public async Task<InvoiceStateResult> ProcessPayment(Invoice invoice)
    {
        return await Task.FromResult(InvoiceStateResult.Failed("Cannot process payment for cancelled invoice."));
    }
}
