using BillingSystem.API.Models;
using BillingSystem.API.DTOs;

namespace BillingSystem.API.Repositories;

public interface IInvoiceRepository : IRepository<Invoice>
{
    Task<Invoice?> GetByTokenAsync(string token);
    Task<Invoice?> GetByInvoiceNumberAsync(string invoiceNumber);
    Task<IEnumerable<Invoice>> GetInvoicesByStatusAsync(InvoiceStatus status);
    Task<IEnumerable<Invoice>> GetInvoicesByCustomerEmailAsync(string email);
    Task<IEnumerable<Invoice>> GetOverdueInvoicesAsync();
    Task<string> GenerateInvoiceNumberAsync();
    Task<InvoiceStatsDto> GetStatsAsync();
    Task<RevenueChartDto> GetRevenueChartAsync(int days);
}
