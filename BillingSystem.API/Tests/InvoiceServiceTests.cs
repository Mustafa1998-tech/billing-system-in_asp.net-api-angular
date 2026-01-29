using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;
using FluentAssertions;
using BillingSystem.API.Services;
using BillingSystem.API.Models;
using BillingSystem.API.DTOs;

namespace BillingSystem.API.Tests;

public class InvoiceServiceTests : IDisposable
{
    private readonly Data.ApplicationDbContext _context;
    private readonly InvoiceService _invoiceService;

    public InvoiceServiceTests()
    {
        // Create in-memory database for testing with unique name
        var options = new DbContextOptionsBuilder<Data.ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new Data.ApplicationDbContext(options);
        _context.Database.EnsureCreated();

        _invoiceService = new InvoiceService(_context);
    }

    [Fact]
    public async Task CreateInvoiceAsync_WithValidRequest_ReturnsInvoice()
    {
        // Arrange
        var request = new CreateInvoiceRequest(
            "John Doe",
            "john@example.com",
            100.50m,
            DateTime.UtcNow.AddDays(30),
            "Test invoice"
        );

        // Act
        var result = await _invoiceService.CreateInvoiceAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.CustomerName.Should().Be("John Doe");
        result.CustomerEmail.Should().Be("john@example.com");
        result.Amount.Should().Be(100.50m);
        result.Status.Should().Be(InvoiceStatus.Draft);
        result.Token.Should().NotBeNullOrEmpty();
        result.InvoiceNumber.Should().StartWith("#");
    }

    [Fact]
    public async Task GetAllInvoicesAsync_WithInvoices_ReturnsAllInvoices()
    {
        // Arrange
        await SeedTestDataAsync();

        // Act
        var result = await _invoiceService.GetAllInvoicesAsync();

        // Assert
        result.Should().HaveCount(3);
        result.Should().BeInDescendingOrder(i => i.CreatedAt);
    }

    [Fact]
    public async Task GetInvoiceByIdAsync_WithValidId_ReturnsInvoice()
    {
        // Arrange
        var invoice = await CreateTestInvoiceAsync();

        // Act
        var result = await _invoiceService.GetInvoiceByIdAsync(invoice.Id);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(invoice.Id);
        result.CustomerName.Should().Be("Test Customer");
    }

    [Fact]
    public async Task GetInvoiceByIdAsync_WithInvalidId_ReturnsNull()
    {
        // Act
        var result = await _invoiceService.GetInvoiceByIdAsync(999);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetInvoiceByTokenAsync_WithValidToken_ReturnsInvoice()
    {
        // Arrange
        var invoice = await CreateTestInvoiceAsync();

        // Act
        var result = await _invoiceService.GetInvoiceByTokenAsync(invoice.Token);

        // Assert
        result.Should().NotBeNull();
        result!.Token.Should().Be(invoice.Token);
    }

    [Fact]
    public async Task IssueInvoiceAsync_WithDraftInvoice_ReturnsIssuedInvoice()
    {
        // Arrange
        var invoice = await CreateTestInvoiceAsync();

        // Act
        var result = await _invoiceService.IssueInvoiceAsync(invoice.Id);

        // Assert
        result.Should().NotBeNull();
        result!.Status.Should().Be(InvoiceStatus.Issued);
    }

    [Fact]
    public async Task IssueInvoiceAsync_WithPaidInvoice_ReturnsNull()
    {
        // Arrange
        var invoice = await CreateTestInvoiceAsync();
        invoice.Status = InvoiceStatus.Paid;
        await _context.SaveChangesAsync();

        // Act
        var result = await _invoiceService.IssueInvoiceAsync(invoice.Id);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task CancelInvoiceAsync_WithIssuedInvoice_ReturnsCancelledInvoice()
    {
        // Arrange
        var invoice = await CreateTestInvoiceAsync();
        invoice.Status = InvoiceStatus.Issued;
        await _context.SaveChangesAsync();

        // Act
        var result = await _invoiceService.CancelInvoiceAsync(invoice.Id);

        // Assert
        result.Should().NotBeNull();
        result!.Status.Should().Be(InvoiceStatus.Cancelled);
    }

    [Fact]
    public async Task CancelInvoiceAsync_WithPaidInvoice_ReturnsNull()
    {
        // Arrange
        var invoice = await CreateTestInvoiceAsync();
        invoice.Status = InvoiceStatus.Paid;
        await _context.SaveChangesAsync();

        // Act
        var result = await _invoiceService.CancelInvoiceAsync(invoice.Id);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetStatsAsync_WithMixedInvoices_ReturnsCorrectStats()
    {
        // Arrange
        await SeedTestDataAsync();

        // Act
        var result = await _invoiceService.GetStatsAsync();

        // Assert
        result.TotalRevenue.Should().Be(200m); // 2 paid invoices
        result.UnpaidCount.Should().Be(1); // 1 issued invoice
        result.PendingCount.Should().Be(0);
        result.FailedCount.Should().Be(0);
    }

    [Fact]
    public async Task GetRevenueChartAsync_WithPaidInvoices_ReturnsChartData()
    {
        // Arrange
        await SeedTestDataAsync();

        // Act
        var result = await _invoiceService.GetRevenueChartAsync(7);

        // Assert
        result.Labels.Should().HaveCount(7);
        result.Values.Should().HaveCount(7);
        result.Values.Sum().Should().Be(200m);
    }

    private async Task<Invoice> CreateTestInvoiceAsync()
    {
        var invoice = new Invoice
        {
            InvoiceNumber = "#TEST001",
            CustomerName = "Test Customer",
            CustomerEmail = "test@example.com",
            Amount = 100m,
            DueDate = DateTime.UtcNow.AddDays(30),
            Status = InvoiceStatus.Draft,
            Token = Guid.NewGuid().ToString()
        };

        _context.Invoices.Add(invoice);
        await _context.SaveChangesAsync();
        return invoice;
    }

    private async Task SeedTestDataAsync()
    {
        var invoices = new List<Invoice>
        {
            new Invoice
            {
                InvoiceNumber = "#TEST001",
                CustomerName = "Customer 1",
                CustomerEmail = "customer1@example.com",
                Amount = 100m,
                DueDate = DateTime.UtcNow.AddDays(30),
                Status = InvoiceStatus.Paid,
                PaidAt = DateTime.UtcNow.AddDays(-1),
                Token = Guid.NewGuid().ToString()
            },
            new Invoice
            {
                InvoiceNumber = "#TEST002",
                CustomerName = "Customer 2",
                CustomerEmail = "customer2@example.com",
                Amount = 100m,
                DueDate = DateTime.UtcNow.AddDays(30),
                Status = InvoiceStatus.Paid,
                PaidAt = DateTime.UtcNow.AddDays(-2),
                Token = Guid.NewGuid().ToString()
            },
            new Invoice
            {
                InvoiceNumber = "#TEST003",
                CustomerName = "Customer 3",
                CustomerEmail = "customer3@example.com",
                Amount = 150m,
                DueDate = DateTime.UtcNow.AddDays(30),
                Status = InvoiceStatus.Issued,
                Token = Guid.NewGuid().ToString()
            }
        };

        _context.Invoices.AddRange(invoices);
        await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
