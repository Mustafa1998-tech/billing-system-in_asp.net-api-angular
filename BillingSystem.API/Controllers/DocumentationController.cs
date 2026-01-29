using Microsoft.AspNetCore.Mvc;

namespace BillingSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentationController : ControllerBase
{
    [HttpGet("endpoints")]
    public IActionResult GetEndpoints()
    {
        var endpoints = new
        {
            title = "Billing System API Endpoints",
            version = "1.0.0",
            baseUrl = Request.Scheme + "://" + Request.Host,
            authentication = new
            {
                type = "JWT Bearer Token",
                login = "/api/auth/login",
                header = "Authorization: Bearer <token>"
            },
            endpoints = new
            {
                authentication = new
                {
                    login = new
                    {
                        method = "POST",
                        path = "/api/auth/login",
                        description = "Authenticate user and return JWT token",
                        body = new { email = "string", password = "string" }
                    }
                },
                invoices = new
                {
                    getAll = new
                    {
                        method = "GET",
                        path = "/api/invoices",
                        auth = true,
                        description = "Get all invoices (Admin only)"
                    },
                    getById = new
                    {
                        method = "GET",
                        path = "/api/invoices/{id}",
                        auth = true,
                        description = "Get invoice by ID"
                    },
                    getByToken = new
                    {
                        method = "GET",
                        path = "/api/invoices/token/{token}",
                        auth = false,
                        description = "Get invoice by public token"
                    },
                    create = new
                    {
                        method = "POST",
                        path = "/api/invoices",
                        auth = true,
                        description = "Create new invoice",
                        body = new
                        {
                            customerName = "string",
                            customerEmail = "string",
                            amount = "decimal",
                            dueDate = "datetime",
                            notes = "string (optional)"
                        }
                    },
                    issue = new
                    {
                        method = "POST",
                        path = "/api/invoices/{id}/issue",
                        auth = true,
                        description = "Issue invoice (Draft → Issued)"
                    },
                    cancel = new
                    {
                        method = "POST",
                        path = "/api/invoices/{id}/cancel",
                        auth = true,
                        description = "Cancel invoice"
                    },
                    stats = new
                    {
                        method = "GET",
                        path = "/api/invoices/stats",
                        auth = true,
                        description = "Get invoice statistics"
                    },
                    revenueChart = new
                    {
                        method = "GET",
                        path = "/api/invoices/revenue-chart",
                        auth = true,
                        description = "Get revenue chart data",
                        query = new { days = "integer (optional, default: 7)" }
                    }
                },
                payments = new
                {
                    createIntent = new
                    {
                        method = "POST",
                        path = "/api/payments/create-intent",
                        auth = false,
                        description = "Create payment intent",
                        body = new { invoiceToken = "string" }
                    },
                    mockSuccess = new
                    {
                        method = "POST",
                        path = "/api/payments/mock-success",
                        auth = false,
                        description = "Process mock payment (testing)",
                        body = new { invoiceToken = "string" }
                    },
                    getByInvoice = new
                    {
                        method = "GET",
                        path = "/api/payments/invoice/{invoiceId}",
                        auth = true,
                        description = "Get payments for specific invoice"
                    }
                }
            },
            dataModels = new
            {
                invoiceStatus = new Dictionary<int, string>
                {
                    { 0, "Draft" },
                    { 1, "Issued" },
                    { 2, "Pending" },
                    { 3, "Paid" },
                    { 4, "Failed" },
                    { 5, "Cancelled" }
                },
                paymentStatus = new Dictionary<int, string>
                {
                    { 0, "Pending" },
                    { 1, "Processing" },
                    { 2, "Succeeded" },
                    { 3, "Failed" }
                },
                userRoles = new[] { "Admin", "Customer" }
            },
            examples = new
            {
                login = new
                {
                    request = new { email = "admin@example.com", password = "admin123" },
                    response = new
                    {
                        token = "eyJhbGciOiJIUzI1NiIs...",
                        user = new { id = 1, email = "admin@example.com", name = "Admin User", role = "Admin" }
                    }
                },
                createInvoice = new
                {
                    request = new
                    {
                        customerName = "Test Customer",
                        customerEmail = "test@example.com",
                        amount = 150.00,
                        dueDate = "2026-02-28T23:44:20",
                        notes = "Test invoice"
                    },
                    response = new
                    {
                        id = 1,
                        invoiceNumber = "#123",
                        customerName = "Test Customer",
                        customerEmail = "test@example.com",
                        amount = 150.00,
                        status = 0,
                        dueDate = "2026-02-28T23:44:20",
                        createdAt = "2026-01-29T20:44:20.261509",
                        paidAt = (DateTime?)null,
                        notes = "Test invoice",
                        token = "35a77d29-3cf0-4265-b90f-e97dbf9ebe68"
                    }
                }
            }
        };

        return Ok(endpoints);
    }

    [HttpGet("status")]
    public IActionResult GetApiStatus()
    {
        var status = new
        {
            status = "Running",
            version = "1.0.0",
            timestamp = DateTime.UtcNow,
            environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development",
            database = "Connected",
            authentication = "JWT Enabled",
            cors = "Configured"
        };

        return Ok(status);
    }
}
