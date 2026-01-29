using BillingSystem.API.Models;
using Microsoft.EntityFrameworkCore;

namespace BillingSystem.API.Extensions;

public static class PaymentExtensions
{
    public static IQueryable<Payment> WithStatus(this IQueryable<Payment> query, PaymentStatus status)
    {
        return query.Where(p => p.Status == status);
    }

    public static IQueryable<Payment> CreatedBetween(this IQueryable<Payment> query, DateTime startDate, DateTime endDate)
    {
        return query.Where(p => p.CreatedAt >= startDate && p.CreatedAt <= endDate);
    }

    public static IQueryable<Payment> CompletedBetween(this IQueryable<Payment> query, DateTime startDate, DateTime endDate)
    {
        return query.Where(p => p.CompletedAt >= startDate && p.CompletedAt <= endDate);
    }

    public static IQueryable<Payment> WithAmountRange(this IQueryable<Payment> query, decimal minAmount, decimal maxAmount)
    {
        return query.Where(p => p.Amount >= minAmount && p.Amount <= maxAmount);
    }

    public static IQueryable<Payment> ForInvoice(this IQueryable<Payment> query, int invoiceId)
    {
        return query.Where(p => p.InvoiceId == invoiceId);
    }

    public static IQueryable<Payment> WithTransactionId(this IQueryable<Payment> query, string transactionId)
    {
        if (string.IsNullOrWhiteSpace(transactionId))
            return query;
            
        return query.Where(p => p.TransactionId != null && p.TransactionId.Contains(transactionId));
    }

    public static IQueryable<Payment> Successful(this IQueryable<Payment> query)
    {
        return query.Where(p => p.Status == PaymentStatus.Succeeded);
    }

    public static IQueryable<Payment> Failed(this IQueryable<Payment> query)
    {
        return query.Where(p => p.Status == PaymentStatus.Failed);
    }

    public static IQueryable<Payment> Pending(this IQueryable<Payment> query)
    {
        return query.Where(p => p.Status == PaymentStatus.Initiated);
    }

    public static async Task<PaymentMetrics> GetMetricsAsync(this IQueryable<Payment> query)
    {
        var payments = await query.ToListAsync();
        
        return new PaymentMetrics
        {
            TotalCount = payments.Count,
            TotalAmount = payments.Sum(p => p.Amount),
            SuccessfulCount = payments.Count(p => p.Status == PaymentStatus.Succeeded),
            SuccessfulAmount = payments.Where(p => p.Status == PaymentStatus.Succeeded).Sum(p => p.Amount),
            FailedCount = payments.Count(p => p.Status == PaymentStatus.Failed),
            FailedAmount = payments.Where(p => p.Status == PaymentStatus.Failed).Sum(p => p.Amount),
            PendingCount = payments.Count(p => p.Status == PaymentStatus.Initiated),
            PendingAmount = payments.Where(p => p.Status == PaymentStatus.Initiated).Sum(p => p.Amount),
            AverageProcessingTime = CalculateAverageProcessingTime(payments)
        };
    }

    private static double? CalculateAverageProcessingTime(List<Payment> payments)
    {
        var completedPayments = payments
            .Where(p => p.CompletedAt.HasValue && p.Status == PaymentStatus.Succeeded)
            .ToList();

        if (!completedPayments.Any())
            return null;

        var totalMinutes = completedPayments
            .Sum(p => (p.CompletedAt!.Value - p.CreatedAt).TotalMinutes);

        return totalMinutes / completedPayments.Count;
    }
}

public class PaymentMetrics
{
    public int TotalCount { get; set; }
    public decimal TotalAmount { get; set; }
    public int SuccessfulCount { get; set; }
    public decimal SuccessfulAmount { get; set; }
    public int FailedCount { get; set; }
    public decimal FailedAmount { get; set; }
    public int PendingCount { get; set; }
    public decimal PendingAmount { get; set; }
    public double? AverageProcessingTime { get; set; } // in minutes
}
