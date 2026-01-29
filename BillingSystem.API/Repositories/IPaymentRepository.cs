using BillingSystem.API.Models;

namespace BillingSystem.API.Repositories;

public interface IPaymentRepository : IRepository<Payment>
{
    Task<IEnumerable<Payment>> GetPaymentsByInvoiceIdAsync(int invoiceId);
    Task<Payment?> GetLatestPaymentByInvoiceIdAsync(int invoiceId);
    Task<IEnumerable<Payment>> GetPaymentsByStatusAsync(PaymentStatus status);
    Task<IEnumerable<Payment>> GetPaymentsByDateRangeAsync(DateTime startDate, DateTime endDate);
}
