using BillingSystem.API.Models;

namespace BillingSystem.API.Observers;

public class InvoiceSubject
{
    private readonly List<IInvoiceObserver> _observers = new();

    public void Attach(IInvoiceObserver observer)
    {
        if (!_observers.Contains(observer))
        {
            _observers.Add(observer);
        }
    }

    public void Detach(IInvoiceObserver observer)
    {
        _observers.Remove(observer);
    }

    public async Task NotifyStatusChangedAsync(Invoice invoice, InvoiceStatus oldStatus, InvoiceStatus newStatus)
    {
        var tasks = _observers.Select(observer => 
            observer.OnInvoiceStatusChanged(invoice, oldStatus, newStatus));
        
        await Task.WhenAll(tasks);
    }

    public async Task NotifyInvoiceCreatedAsync(Invoice invoice)
    {
        var tasks = _observers.Select(observer => 
            observer.OnInvoiceCreated(invoice));
        
        await Task.WhenAll(tasks);
    }

    public async Task NotifyInvoicePaidAsync(Invoice invoice, Payment payment)
    {
        var tasks = _observers.Select(observer => 
            observer.OnInvoicePaid(invoice, payment));
        
        await Task.WhenAll(tasks);
    }

    public async Task NotifyInvoiceOverdueAsync(Invoice invoice)
    {
        var tasks = _observers.Select(observer => 
            observer.OnInvoiceOverdue(invoice));
        
        await Task.WhenAll(tasks);
    }
}
