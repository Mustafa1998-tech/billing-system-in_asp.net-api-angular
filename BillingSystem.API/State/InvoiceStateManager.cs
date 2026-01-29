using BillingSystem.API.Models;

namespace BillingSystem.API.State;

public class InvoiceStateManager
{
    private readonly Dictionary<InvoiceStatus, IInvoiceState> _states;
    private readonly Observers.InvoiceSubject _invoiceSubject;

    public InvoiceStateManager(Observers.InvoiceSubject invoiceSubject)
    {
        _invoiceSubject = invoiceSubject;
        _states = new Dictionary<InvoiceStatus, IInvoiceState>
        {
            { InvoiceStatus.Draft, new DraftState() },
            { InvoiceStatus.Issued, new IssuedState() },
            { InvoiceStatus.Pending, new PendingState() },
            { InvoiceStatus.Paid, new PaidState() },
            { InvoiceStatus.Failed, new FailedState() },
            { InvoiceStatus.Cancelled, new CancelledState() }
        };
    }

    public IInvoiceState GetCurrentState(Invoice invoice)
    {
        return _states[invoice.Status];
    }

    public async Task<InvoiceStateResult> TransitionToAsync(Invoice invoice, InvoiceStatus targetStatus)
    {
        var currentState = GetCurrentState(invoice);
        var oldStatus = invoice.Status;

        if (!await currentState.CanTransitionTo(targetStatus))
        {
            return InvoiceStateResult.Failed($"Cannot transition from {oldStatus} to {targetStatus}");
        }

        var targetState = _states[targetStatus];
        InvoiceStateResult result;

        switch (targetStatus)
        {
            case InvoiceStatus.Issued:
                result = await currentState.IssueInvoice(invoice);
                break;
            case InvoiceStatus.Cancelled:
                result = await currentState.CancelInvoice(invoice);
                break;
            case InvoiceStatus.Paid:
                result = await currentState.MarkAsPaid(invoice);
                break;
            case InvoiceStatus.Failed:
                result = await currentState.MarkAsFailed(invoice);
                break;
            case InvoiceStatus.Pending:
                result = await currentState.ProcessPayment(invoice);
                break;
            default:
                result = InvoiceStateResult.Failed($"Invalid target status: {targetStatus}");
                break;
        }

        if (result.Success && oldStatus != invoice.Status)
        {
            await _invoiceSubject.NotifyStatusChangedAsync(invoice, oldStatus, invoice.Status);
        }

        return result;
    }

    public async Task<InvoiceStateResult> IssueInvoiceAsync(Invoice invoice)
    {
        return await TransitionToAsync(invoice, InvoiceStatus.Issued);
    }

    public async Task<InvoiceStateResult> CancelInvoiceAsync(Invoice invoice)
    {
        return await TransitionToAsync(invoice, InvoiceStatus.Cancelled);
    }

    public async Task<InvoiceStateResult> MarkAsPaidAsync(Invoice invoice)
    {
        return await TransitionToAsync(invoice, InvoiceStatus.Paid);
    }

    public async Task<InvoiceStateResult> MarkAsFailedAsync(Invoice invoice)
    {
        return await TransitionToAsync(invoice, InvoiceStatus.Failed);
    }

    public async Task<InvoiceStateResult> ProcessPaymentAsync(Invoice invoice)
    {
        return await TransitionToAsync(invoice, InvoiceStatus.Pending);
    }
}
