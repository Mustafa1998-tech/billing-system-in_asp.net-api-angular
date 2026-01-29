using Microsoft.EntityFrameworkCore;
using BillingSystem.API.Models;
using BillingSystem.API.Data;

namespace BillingSystem.API.Tests.Factories;

public class DatabaseFixture : IDisposable
{
    public ApplicationDbContext Context { get; private set; }

    public DatabaseFixture()
    {
        // Create in-memory SQL Server database for testing
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase("TestBillingDatabase")
            .Options;

        Context = new ApplicationDbContext(options);
        Context.Database.EnsureCreated();
    }

    public void SeedTestData()
    {
        // Clear existing data
        Context.Invoices.RemoveRange(Context.Invoices);
        Context.Users.RemoveRange(Context.Users);
        Context.Payments.RemoveRange(Context.Payments);
        Context.SaveChanges();

        // Add test users
        var users = TestDataFactory.CreateTestUsers(2);
        Context.Users.AddRange(users);
        Context.SaveChanges();

        // Add test invoices
        var invoices = TestDataFactory.CreateTestInvoices(3);
        Context.Invoices.AddRange(invoices);
        Context.SaveChanges();

        // Add test payments
        var payments = new List<Payment>
        {
            TestDataFactory.CreateTestPayment(1, 1, 100m, PaymentStatus.Succeeded),
            TestDataFactory.CreateTestPayment(2, 2, 200m, PaymentStatus.Succeeded),
            TestDataFactory.CreateTestPayment(3, 3, 150m, PaymentStatus.Failed)
        };
        Context.Payments.AddRange(payments);
        Context.SaveChanges();
    }

    public void ClearData()
    {
        Context.Invoices.RemoveRange(Context.Invoices);
        Context.Users.RemoveRange(Context.Users);
        Context.Payments.RemoveRange(Context.Payments);
        Context.SaveChanges();
    }

    public void Dispose()
    {
        Context.Dispose();
    }
}
