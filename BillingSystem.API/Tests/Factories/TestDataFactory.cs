using BillingSystem.API.Models;
using BillingSystem.API.DTOs;

namespace BillingSystem.API.Tests.Factories;

public static class TestDataFactory
{
    public static User CreateTestUser(
        string email = "test@example.com",
        string name = "Test User",
        string role = "Admin")
    {
        return new User
        {
            Id = 1,
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
            Name = name,
            Role = role,
            CreatedAt = DateTime.UtcNow
        };
    }

    public static Invoice CreateTestInvoice(
        int id = 1,
        string customerName = "Test Customer",
        string customerEmail = "customer@example.com",
        decimal amount = 100m,
        InvoiceStatus status = InvoiceStatus.Draft,
        DateTime? dueDate = null)
    {
        return new Invoice
        {
            Id = id,
            InvoiceNumber = $"#{id + 122}",
            CustomerName = customerName,
            CustomerEmail = customerEmail,
            Amount = amount,
            Status = status,
            DueDate = dueDate ?? DateTime.UtcNow.AddDays(30),
            CreatedAt = DateTime.UtcNow,
            PaidAt = status == InvoiceStatus.Paid ? DateTime.UtcNow : null,
            Notes = "Test invoice notes",
            Token = Guid.NewGuid().ToString(),
            Payments = new List<Payment>()
        };
    }

    public static CreateInvoiceRequest CreateCreateInvoiceRequest(
        string customerName = "New Customer",
        string customerEmail = "new@example.com",
        decimal amount = 250m,
        DateTime? dueDate = null,
        string notes = "New invoice notes")
    {
        return new CreateInvoiceRequest(
            customerName,
            customerEmail,
            amount,
            dueDate ?? DateTime.UtcNow.AddDays(30),
            notes
        );
    }

    public static LoginRequest CreateLoginRequest(
        string email = "admin@example.com",
        string password = "admin123")
    {
        return new LoginRequest(email, password);
    }

    public static LoginResponse CreateLoginResponse(
        string token = "test-token",
        UserDto? userDto = null)
    {
        return new LoginResponse(
            token,
            userDto ?? new UserDto(1, "admin@example.com", "Admin User", "Admin")
        );
    }

    public static Payment CreateTestPayment(
        int id = 1,
        int invoiceId = 1,
        decimal amount = 100m,
        PaymentStatus status = PaymentStatus.Succeeded,
        string? transactionId = null)
    {
        return new Payment
        {
            Id = id,
            InvoiceId = invoiceId,
            Amount = amount,
            Status = status,
            TransactionId = transactionId ?? Guid.NewGuid().ToString(),
            CreatedAt = DateTime.UtcNow
        };
    }

    public static List<Invoice> CreateTestInvoices(int count = 3)
    {
        var invoices = new List<Invoice>();
        for (int i = 1; i <= count; i++)
        {
            var status = i switch
            {
                1 => InvoiceStatus.Paid,
                2 => InvoiceStatus.Issued,
                3 => InvoiceStatus.Draft,
                _ => InvoiceStatus.Draft
            };

            invoices.Add(CreateTestInvoice(
                id: i,
                customerName: $"Customer {i}",
                customerEmail: $"customer{i}@example.com",
                amount: 100m * i,
                status: status
            ));
        }
        return invoices;
    }

    public static List<User> CreateTestUsers(int count = 2)
    {
        var users = new List<User>();
        for (int i = 1; i <= count; i++)
        {
            users.Add(CreateTestUser(
                email: $"user{i}@example.com",
                name: $"User {i}",
                role: i == 1 ? "Admin" : "Customer"
            ));
        }
        return users;
    }

    public static InvoiceStatsDto CreateTestStats(
        decimal totalRevenue = 500m,
        int unpaidCount = 2,
        int pendingCount = 1,
        int failedCount = 0)
    {
        return new InvoiceStatsDto(totalRevenue, unpaidCount, pendingCount, failedCount);
    }

    public static RevenueChartDto CreateTestRevenueChart(int days = 7)
    {
        var labels = new List<string>();
        var values = new List<decimal>();

        for (int i = days - 1; i >= 0; i--)
        {
            var date = DateTime.UtcNow.AddDays(-i).Date;
            labels.Add(date.ToString("MMM dd"));
            values.Add(50m * (i + 1)); // Sample revenue data
        }

        return new RevenueChartDto(labels, values);
    }
}
