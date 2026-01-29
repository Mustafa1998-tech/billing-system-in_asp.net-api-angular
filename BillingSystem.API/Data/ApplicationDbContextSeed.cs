using Microsoft.EntityFrameworkCore;
using BillingSystem.API.Models;
using Serilog;
using ILogger = Serilog.ILogger;

namespace BillingSystem.API.Data;

public class ApplicationDbContextSeed
{
    public static async Task SeedAsync(ApplicationDbContext context, ILogger logger)
    {
        await SeedUsersAsync(context, logger);
        await SeedInvoicesAsync(context, logger);
        await SeedPaymentsAsync(context, logger);
        
        await context.SaveChangesAsync();
        logger.Information("Database seeding completed successfully");
    }

    private static async Task SeedUsersAsync(ApplicationDbContext context, ILogger logger)
    {
        logger.Information("Starting user seeding...");
        
        if (await context.Users.AnyAsync())
        {
            logger.Information("Users already exist, skipping seeding");
            return;
        }

        var users = new[]
        {
            new User
            {
                Email = "admin@example.com",
                Name = "Admin User",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                Role = "Admin",
                CreatedAt = DateTime.UtcNow.AddDays(-30)
            },
            new User
            {
                Email = "customer@example.com", 
                Name = "Customer User",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("customer123"),
                Role = "Customer",
                CreatedAt = DateTime.UtcNow.AddDays(-25)
            },
            new User
            {
                Email = "john.doe@company.com",
                Name = "John Doe",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                Role = "Customer",
                CreatedAt = DateTime.UtcNow.AddDays(-20)
            },
            new User
            {
                Email = "jane.smith@business.com",
                Name = "Jane Smith",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                Role = "Customer",
                CreatedAt = DateTime.UtcNow.AddDays(-15)
            }
        };

        await context.Users.AddRangeAsync(users);
        await context.SaveChangesAsync();
        logger.Information($"Created {users.Length} users");
    }

    private static async Task SeedInvoicesAsync(ApplicationDbContext context, ILogger logger)
    {
        logger.Information("Starting invoice seeding...");
        
        if (await context.Invoices.AnyAsync())
        {
            logger.Information("Invoices already exist, skipping seeding");
            return;
        }

        var invoices = new[]
        {
            new Invoice
            {
                InvoiceNumber = "INV-2024-001",
                CustomerName = "John Doe",
                CustomerEmail = "john.doe@company.com",
                Amount = 1500.00m,
                Status = InvoiceStatus.Paid,
                DueDate = DateTime.UtcNow.AddDays(-10),
                CreatedAt = DateTime.UtcNow.AddDays(-20),
                PaidAt = DateTime.UtcNow.AddDays(-12),
                Notes = "Web development services - Q1 2024",
                Token = Guid.NewGuid().ToString()
            },
            new Invoice
            {
                InvoiceNumber = "INV-2024-002",
                CustomerName = "Jane Smith",
                CustomerEmail = "jane.smith@business.com",
                Amount = 2500.00m,
                Status = InvoiceStatus.Pending,
                DueDate = DateTime.UtcNow.AddDays(5),
                CreatedAt = DateTime.UtcNow.AddDays(-10),
                Notes = "Mobile app development - Phase 1",
                Token = Guid.NewGuid().ToString()
            },
            new Invoice
            {
                InvoiceNumber = "INV-2024-003",
                CustomerName = "Acme Corporation",
                CustomerEmail = "billing@acme.com",
                Amount = 5000.00m,
                Status = InvoiceStatus.Issued,
                DueDate = DateTime.UtcNow.AddDays(15),
                CreatedAt = DateTime.UtcNow.AddDays(-5),
                Notes = "Enterprise software license",
                Token = Guid.NewGuid().ToString()
            },
            new Invoice
            {
                InvoiceNumber = "INV-2024-004",
                CustomerName = "Tech Startup Inc",
                CustomerEmail = "finance@techstartup.com",
                Amount = 750.00m,
                Status = InvoiceStatus.Draft,
                DueDate = DateTime.UtcNow.AddDays(30),
                CreatedAt = DateTime.UtcNow.AddDays(-2),
                Notes = "Consulting services - Initial assessment",
                Token = Guid.NewGuid().ToString()
            },
            new Invoice
            {
                InvoiceNumber = "INV-2024-005",
                CustomerName = "Global Enterprises",
                CustomerEmail = "accounts@global.com",
                Amount = 3200.00m,
                Status = InvoiceStatus.Failed,
                DueDate = DateTime.UtcNow.AddDays(-5),
                CreatedAt = DateTime.UtcNow.AddDays(-25),
                Notes = "Cloud infrastructure setup",
                Token = Guid.NewGuid().ToString()
            },
            new Invoice
            {
                InvoiceNumber = "INV-2024-006",
                CustomerName = "John Doe",
                CustomerEmail = "john.doe@company.com",
                Amount = 800.00m,
                Status = InvoiceStatus.Cancelled,
                DueDate = DateTime.UtcNow.AddDays(-20),
                CreatedAt = DateTime.UtcNow.AddDays(-35),
                Notes = "Cancelled project - Refund processed",
                Token = Guid.NewGuid().ToString()
            }
        };

        await context.Invoices.AddRangeAsync(invoices);
        await context.SaveChangesAsync();
        logger.Information($"Created {invoices.Length} invoices");
    }

    private static async Task SeedPaymentsAsync(ApplicationDbContext context, ILogger logger)
    {
        logger.Information("Starting payment seeding...");
        
        if (await context.Payments.AnyAsync())
        {
            logger.Information("Payments already exist, skipping seeding");
            return;
        }

        var invoices = await context.Invoices.ToListAsync();
        var payments = new List<Payment>();

        foreach (var invoice in invoices)
        {
            if (invoice.Status == InvoiceStatus.Paid)
            {
                payments.Add(new Payment
                {
                    InvoiceId = invoice.Id,
                    Amount = invoice.Amount,
                    Status = PaymentStatus.Succeeded,
                    TransactionId = $"TXN-{Guid.NewGuid():N}",
                    GatewayResponse = "{\"status\": \"success\", \"message\": \"Payment completed\"}",
                    CreatedAt = invoice.PaidAt ?? DateTime.UtcNow.AddDays(-1),
                    CompletedAt = invoice.PaidAt
                });
            }
            else if (invoice.Status == InvoiceStatus.Pending)
            {
                payments.Add(new Payment
                {
                    InvoiceId = invoice.Id,
                    Amount = invoice.Amount * 0.5m, // Partial payment
                    Status = PaymentStatus.Processing,
                    TransactionId = $"TXN-{Guid.NewGuid():N}",
                    GatewayResponse = "{\"status\": \"processing\", \"message\": \"Payment in progress\"}",
                    CreatedAt = DateTime.UtcNow.AddDays(-2)
                });
            }
            else if (invoice.Status == InvoiceStatus.Failed)
            {
                payments.Add(new Payment
                {
                    InvoiceId = invoice.Id,
                    Amount = invoice.Amount,
                    Status = PaymentStatus.Failed,
                    TransactionId = $"TXN-{Guid.NewGuid():N}",
                    GatewayResponse = "{\"status\": \"failed\", \"error\": \"Insufficient funds\"}",
                    CreatedAt = DateTime.UtcNow.AddDays(-10)
                });
            }
        }

        if (payments.Any())
        {
            await context.Payments.AddRangeAsync(payments);
            await context.SaveChangesAsync();
            logger.Information($"Created {payments.Count} payments");
        }
    }
}
