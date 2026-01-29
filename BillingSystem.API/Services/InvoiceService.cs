using Microsoft.EntityFrameworkCore;
using BillingSystem.API.Models;
using BillingSystem.API.DTOs;

namespace BillingSystem.API.Services;

public interface IInvoiceService
{
    Task<List<Invoice>> GetAllInvoicesAsync();
    Task<Invoice?> GetInvoiceByIdAsync(int id);
    Task<Invoice?> GetInvoiceByTokenAsync(string token);
    Task<Invoice> CreateInvoiceAsync(CreateInvoiceRequest request);
    Task<Invoice?> IssueInvoiceAsync(int id);
    Task<Invoice?> CancelInvoiceAsync(int id);
    Task<InvoiceStatsDto> GetStatsAsync();
    Task<RevenueChartDto> GetRevenueChartAsync(int days);
}

public class InvoiceService : IInvoiceService
{
    private readonly Data.ApplicationDbContext _context;

    public InvoiceService(Data.ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Invoice>> GetAllInvoicesAsync()
    {
        return await _context.Invoices
            .Include(i => i.Payments)
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();
    }

    public async Task<Invoice?> GetInvoiceByIdAsync(int id)
    {
        return await _context.Invoices
            .Include(i => i.Payments)
            .FirstOrDefaultAsync(i => i.Id == id);
    }

    public async Task<Invoice?> GetInvoiceByTokenAsync(string token)
    {
        return await _context.Invoices
            .Include(i => i.Payments)
            .FirstOrDefaultAsync(i => i.Token == token);
    }

    public async Task<Invoice> CreateInvoiceAsync(CreateInvoiceRequest request)
    {
        var invoiceNumber = await GenerateInvoiceNumberAsync();

        var invoice = new Invoice
        {
            InvoiceNumber = invoiceNumber,
            CustomerName = request.CustomerName,
            CustomerEmail = request.CustomerEmail,
            Amount = request.Amount,
            DueDate = request.DueDate,
            Notes = request.Notes,
            Status = InvoiceStatus.Draft,
            Token = Guid.NewGuid().ToString()
        };

        _context.Invoices.Add(invoice);
        await _context.SaveChangesAsync();

        return invoice;
    }

    public async Task<Invoice?> IssueInvoiceAsync(int id)
    {
        var invoice = await GetInvoiceByIdAsync(id);
        if (invoice == null || invoice.Status != InvoiceStatus.Draft)
        {
            return null;
        }

        invoice.Status = InvoiceStatus.Issued;
        await _context.SaveChangesAsync();

        // TODO: Send email to customer

        return invoice;
    }

    public async Task<Invoice?> CancelInvoiceAsync(int id)
    {
        var invoice = await GetInvoiceByIdAsync(id);
        if (invoice == null || invoice.Status == InvoiceStatus.Paid)
        {
            return null;
        }

        invoice.Status = InvoiceStatus.Cancelled;
        await _context.SaveChangesAsync();

        return invoice;
    }

    public async Task<InvoiceStatsDto> GetStatsAsync()
    {
        var invoices = await _context.Invoices.ToListAsync();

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
        var invoices = await _context.Invoices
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

    private async Task<string> GenerateInvoiceNumberAsync()
    {
        var lastInvoice = await _context.Invoices
            .OrderByDescending(i => i.Id)
            .FirstOrDefaultAsync();

        var nextNumber = (lastInvoice?.Id ?? 0) + 1;
        return $"#{nextNumber + 122}"; // Start from #123
    }
}
