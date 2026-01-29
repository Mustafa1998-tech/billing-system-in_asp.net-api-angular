using Microsoft.EntityFrameworkCore;
using BillingSystem.API.Models;
using BillingSystem.API.DTOs;

namespace BillingSystem.API.Repositories;

public class InvoiceRepository : Repository<Invoice>, IInvoiceRepository
{
    public InvoiceRepository(DbContext context) : base(context)
    {
    }

    public async Task<Invoice?> GetByTokenAsync(string token)
    {
        return await _dbSet
            .Include(i => i.Payments)
            .FirstOrDefaultAsync(i => i.Token == token);
    }

    public async Task<Invoice?> GetByInvoiceNumberAsync(string invoiceNumber)
    {
        return await _dbSet
            .Include(i => i.Payments)
            .FirstOrDefaultAsync(i => i.InvoiceNumber == invoiceNumber);
    }

    public async Task<IEnumerable<Invoice>> GetInvoicesByStatusAsync(InvoiceStatus status)
    {
        return await _dbSet
            .Include(i => i.Payments)
            .Where(i => i.Status == status)
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Invoice>> GetInvoicesByCustomerEmailAsync(string email)
    {
        return await _dbSet
            .Include(i => i.Payments)
            .Where(i => i.CustomerEmail == email)
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Invoice>> GetOverdueInvoicesAsync()
    {
        var today = DateTime.UtcNow.Date;
        return await _dbSet
            .Include(i => i.Payments)
            .Where(i => i.DueDate < today && 
                       (i.Status == InvoiceStatus.Issued || i.Status == InvoiceStatus.Pending))
            .OrderByDescending(i => i.DueDate)
            .ToListAsync();
    }

    public async Task<string> GenerateInvoiceNumberAsync()
    {
        var lastInvoice = await _dbSet
            .OrderByDescending(i => i.Id)
            .FirstOrDefaultAsync();

        var nextNumber = (lastInvoice?.Id ?? 0) + 1;
        return $"#{nextNumber + 122}"; // Start from #123
    }

    public async Task<InvoiceStatsDto> GetStatsAsync()
    {
        var invoices = await _dbSet.ToListAsync();

        var totalRevenue = invoices
            .Where(i => i.Status == InvoiceStatus.Paid)
            .Sum(i => i.Amount);

        var unpaidCount = invoices
            .Count(i => i.Status == InvoiceStatus.Issued);

        var pendingCount = invoices
            .Count(i => i.Status == InvoiceStatus.Pending);

        var failedCount = invoices
            .Count(i => i.Status == InvoiceStatus.Failed);

        return new InvoiceStatsDto(totalRevenue, unpaidCount, pendingCount, failedCount);
    }

    public async Task<RevenueChartDto> GetRevenueChartAsync(int days)
    {
        var startDate = DateTime.UtcNow.AddDays(-days);
        var invoices = await _dbSet
            .Where(i => i.Status == InvoiceStatus.Paid && i.PaidAt >= startDate)
            .ToListAsync();

        var labels = new List<string>();
        var values = new List<decimal>();

        for (int i = days - 1; i >= 0; i--)
        {
            var date = DateTime.UtcNow.AddDays(-i).Date;
            labels.Add(date.ToString("MMM dd"));
            
            var dailyRevenue = invoices
                .Where(inv => inv.PaidAt?.Date == date)
                .Sum(inv => inv.Amount);
            
            values.Add(dailyRevenue);
        }

        return new RevenueChartDto(labels, values);
    }
}
