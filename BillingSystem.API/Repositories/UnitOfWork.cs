using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using BillingSystem.API.Models;
using BillingSystem.API.Data;

namespace BillingSystem.API.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IDbContextTransaction? _transaction;
    
    private IInvoiceRepository? _invoices;
    private IPaymentRepository? _payments;
    private IRepository<User>? _users;
    private IRepository<WebhookLog>? _webhookLogs;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
    }

    public IInvoiceRepository Invoices => 
        _invoices ??= new InvoiceRepository(_context);
    
    public IPaymentRepository Payments => 
        _payments ??= new PaymentRepository(_context);
    
    public IRepository<User> Users => 
        _users ??= new Repository<User>(_context);
    
    public IRepository<WebhookLog> WebhookLogs => 
        _webhookLogs ??= new Repository<WebhookLog>(_context);

    public async Task<int> CompleteAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        try
        {
            await _context.SaveChangesAsync();
            await _transaction?.CommitAsync()!;
        }
        catch
        {
            await RollbackTransactionAsync();
            throw;
        }
    }

    public async Task RollbackTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}
