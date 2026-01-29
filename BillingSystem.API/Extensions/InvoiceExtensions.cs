using BillingSystem.API.Models;
using BillingSystem.API.DTOs;
using Microsoft.EntityFrameworkCore;

namespace BillingSystem.API.Extensions;

public static class InvoiceExtensions
{
    public static IQueryable<Invoice> WithStatus(this IQueryable<Invoice> query, InvoiceStatus status)
    {
        return query.Where(i => i.Status == status);
    }

    public static IQueryable<Invoice> WithCustomerEmail(this IQueryable<Invoice> query, string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return query;
            
        return query.Where(i => i.CustomerEmail.Contains(email));
    }

    public static IQueryable<Invoice> CreatedBetween(this IQueryable<Invoice> query, DateTime startDate, DateTime endDate)
    {
        return query.Where(i => i.CreatedAt >= startDate && i.CreatedAt <= endDate);
    }

    public static IQueryable<Invoice> DueBetween(this IQueryable<Invoice> query, DateTime startDate, DateTime endDate)
    {
        return query.Where(i => i.DueDate >= startDate && i.DueDate <= endDate);
    }

    public static IQueryable<Invoice> Overdue(this IQueryable<Invoice> query)
    {
        var today = DateTime.UtcNow.Date;
        return query.Where(i => i.DueDate < today && 
                               (i.Status == InvoiceStatus.Issued || i.Status == InvoiceStatus.Pending));
    }

    public static IQueryable<Invoice> DueWithinDays(this IQueryable<Invoice> query, int days)
    {
        var targetDate = DateTime.UtcNow.Date.AddDays(days);
        return query.Where(i => i.DueDate <= targetDate && i.DueDate >= DateTime.UtcNow.Date);
    }

    public static IQueryable<Invoice> WithAmountRange(this IQueryable<Invoice> query, decimal minAmount, decimal maxAmount)
    {
        return query.Where(i => i.Amount >= minAmount && i.Amount <= maxAmount);
    }

    public static IQueryable<Invoice> SearchInvoices(this IQueryable<Invoice> query, string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return query;

        return query.Search(searchTerm, 
            i => i.InvoiceNumber,
            i => i.CustomerName,
            i => i.CustomerEmail,
            i => i.Notes!);
    }

    public static IQueryable<InvoiceSummaryDto> ToSummaryDto(this IQueryable<Invoice> query)
    {
        return query.Select(i => new InvoiceSummaryDto(
            i.Id,
            i.InvoiceNumber,
            i.CustomerName,
            i.CustomerEmail,
            i.Amount,
            i.Status,
            i.DueDate,
            i.CreatedAt,
            i.PaidAt,
            i.Status == InvoiceStatus.Issued || i.Status == InvoiceStatus.Pending 
                ? (int?)DateTime.UtcNow.Date.Subtract(i.DueDate.Date).TotalDays 
                : null
        ));
    }

    public static async Task<InvoiceMetrics> GetMetricsAsync(this IQueryable<Invoice> query)
    {
        var invoices = await query.ToListAsync();
        
        return new InvoiceMetrics
        {
            TotalCount = invoices.Count,
            TotalAmount = invoices.Sum(i => i.Amount),
            PaidCount = invoices.Count(i => i.Status == InvoiceStatus.Paid),
            PaidAmount = invoices.Where(i => i.Status == InvoiceStatus.Paid).Sum(i => i.Amount),
            UnpaidCount = invoices.Count(i => i.Status == InvoiceStatus.Issued),
            UnpaidAmount = invoices.Where(i => i.Status == InvoiceStatus.Issued).Sum(i => i.Amount),
            PendingCount = invoices.Count(i => i.Status == InvoiceStatus.Pending),
            PendingAmount = invoices.Where(i => i.Status == InvoiceStatus.Pending).Sum(i => i.Amount),
            OverdueCount = invoices.Count(i => i.DueDate < DateTime.UtcNow.Date && 
                                            (i.Status == InvoiceStatus.Issued || i.Status == InvoiceStatus.Pending)),
            OverdueAmount = invoices.Where(i => i.DueDate < DateTime.UtcNow.Date && 
                                              (i.Status == InvoiceStatus.Issued || i.Status == InvoiceStatus.Pending))
                                  .Sum(i => i.Amount)
        };
    }
}

public class InvoiceMetrics
{
    public int TotalCount { get; set; }
    public decimal TotalAmount { get; set; }
    public int PaidCount { get; set; }
    public decimal PaidAmount { get; set; }
    public int UnpaidCount { get; set; }
    public decimal UnpaidAmount { get; set; }
    public int PendingCount { get; set; }
    public decimal PendingAmount { get; set; }
    public int OverdueCount { get; set; }
    public decimal OverdueAmount { get; set; }
}
