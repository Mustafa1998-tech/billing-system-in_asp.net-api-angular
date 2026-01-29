using BillingSystem.API.Models;

namespace BillingSystem.API.State;

public interface IInvoiceState
{
    InvoiceStatus Status { get; }
    Task<bool> CanTransitionTo(InvoiceStatus targetStatus);
    Task<InvoiceStateResult> IssueInvoice(Invoice invoice);
    Task<InvoiceStateResult> CancelInvoice(Invoice invoice);
    Task<InvoiceStateResult> MarkAsPaid(Invoice invoice);
    Task<InvoiceStateResult> MarkAsFailed(Invoice invoice);
    Task<InvoiceStateResult> ProcessPayment(Invoice invoice);
}
