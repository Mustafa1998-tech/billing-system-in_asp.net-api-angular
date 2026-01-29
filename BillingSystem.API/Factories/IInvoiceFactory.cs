using BillingSystem.API.Models;
using BillingSystem.API.DTOs;

namespace BillingSystem.API.Factories;

public interface IInvoiceFactory
{
    Invoice CreateInvoice(CreateInvoiceRequest request);
    Invoice CreateInvoiceFromTemplate(InvoiceTemplate template);
    Invoice CreateRecurringInvoice(RecurringInvoiceTemplate template);
    Payment CreatePaymentForInvoice(Invoice invoice, decimal amount);
}
