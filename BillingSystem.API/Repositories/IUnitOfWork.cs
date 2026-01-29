using BillingSystem.API.Models;

namespace BillingSystem.API.Repositories;

public interface IUnitOfWork : IDisposable
{
    IInvoiceRepository Invoices { get; }
    IPaymentRepository Payments { get; }
    IRepository<User> Users { get; }
    IRepository<WebhookLog> WebhookLogs { get; }
    
    Task<int> CompleteAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
