using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using System.Net.Http;
using System.Text;
using Xunit;
using FluentAssertions;
using System.Text.Json;
using BillingSystem.API.DTOs;
using BillingSystem.API.Models;

namespace BillingSystem.API.Tests.IntegrationTests;

public class ApiIntegrationTests : IClassFixture<CustomWebApplicationFactory>, IDisposable
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly Data.ApplicationDbContext _context;
    private readonly HttpClient _client;
    private string? _authToken;

    public ApiIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
        
        // Get the test database context
        var scope = _factory.Services.CreateScope();
        _context = scope.ServiceProvider.GetRequiredService<Data.ApplicationDbContext>();
        _context.Database.EnsureCreated();
        
        // Seed test data
        SeedTestData();
    }

    private void SeedTestData()
    {
        var adminUser = new User
        {
            Email = "admin@example.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
            Name = "Admin User",
            Role = "Admin"
        };

        _context.Users.Add(adminUser);
        _context.SaveChanges();
    }

    private async Task AuthenticateAsync()
    {
        if (!string.IsNullOrEmpty(_authToken))
            return;

        var loginRequest = new LoginRequest("admin@example.com", "admin123");
        var content = new StringContent(
            JsonSerializer.Serialize(loginRequest),
            Encoding.UTF8,
            "application/json");

        var response = await _client.PostAsync("/api/auth/login", content);
        response.EnsureSuccessStatusCode();

        var responseContent = await response.Content.ReadAsStringAsync();
        var loginResponse = JsonSerializer.Deserialize<LoginResponse>(responseContent, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        _authToken = loginResponse!.Token;
        _client.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _authToken);
    }

    [Fact]
    public async Task Login_WithValidCredentials_ReturnsToken()
    {
        // Arrange
        var loginRequest = new LoginRequest("admin@example.com", "admin123");
        var content = new StringContent(
            JsonSerializer.Serialize(loginRequest),
            Encoding.UTF8,
            "application/json");

        // Act
        var response = await _client.PostAsync("/api/auth/login", content);

        // Assert
        response.EnsureSuccessStatusCode();
        var responseContent = await response.Content.ReadAsStringAsync();
        var loginResponse = JsonSerializer.Deserialize<LoginResponse>(responseContent, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        loginResponse.Should().NotBeNull();
        loginResponse!.Token.Should().NotBeNullOrEmpty();
        loginResponse.User.Email.Should().Be("admin@example.com");
    }

    [Fact]
    public async Task GetInvoices_WithoutAuthentication_ReturnsUnauthorized()
    {
        // Act
        var response = await _client.GetAsync("/api/invoices");

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task CreateInvoice_WithAuthentication_ReturnsCreatedInvoice()
    {
        // Arrange
        await AuthenticateAsync();

        var createRequest = new CreateInvoiceRequest(
            "John Doe",
            "john@example.com",
            250.00m,
            DateTime.UtcNow.AddDays(30),
            "Test invoice"
        );

        var content = new StringContent(
            JsonSerializer.Serialize(createRequest),
            Encoding.UTF8,
            "application/json");

        // Act
        var response = await _client.PostAsync("/api/invoices", content);

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.Created);
        
        var responseContent = await response.Content.ReadAsStringAsync();
        var invoice = JsonSerializer.Deserialize<Invoice>(responseContent, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        invoice.Should().NotBeNull();
        invoice!.CustomerName.Should().Be("John Doe");
        invoice.Amount.Should().Be(250.00m);
        invoice.Status.Should().Be(InvoiceStatus.Draft);
    }

    [Fact]
    public async Task GetInvoiceByToken_WithValidToken_ReturnsInvoice()
    {
        // Arrange
        await AuthenticateAsync();

        // First create an invoice
        var createRequest = new CreateInvoiceRequest(
            "Jane Doe",
            "jane@example.com",
            150.00m,
            DateTime.UtcNow.AddDays(30),
            "Test invoice"
        );

        var createContent = new StringContent(
            JsonSerializer.Serialize(createRequest),
            Encoding.UTF8,
            "application/json");

        var createResponse = await _client.PostAsync("/api/invoices", createContent);
        createResponse.EnsureSuccessStatusCode();

        var createResponseContent = await createResponse.Content.ReadAsStringAsync();
        var createdInvoice = JsonSerializer.Deserialize<Invoice>(createResponseContent, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        // Act - Get invoice by token (no authentication required)
        var response = await _client.GetAsync($"/api/invoices/token/{createdInvoice!.Token}");

        // Assert
        response.EnsureSuccessStatusCode();
        
        var responseContent = await response.Content.ReadAsStringAsync();
        var invoice = JsonSerializer.Deserialize<Invoice>(responseContent, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        invoice.Should().NotBeNull();
        invoice!.Token.Should().Be(createdInvoice.Token);
        invoice.CustomerName.Should().Be("Jane Doe");
    }

    [Fact]
    public async Task IssueInvoice_WithAuthentication_ChangesStatusToIssued()
    {
        // Arrange
        await AuthenticateAsync();

        // Create an invoice
        var createRequest = new CreateInvoiceRequest(
            "Test Customer",
            "test@example.com",
            100.00m,
            DateTime.UtcNow.AddDays(30),
            "Test invoice"
        );

        var createContent = new StringContent(
            JsonSerializer.Serialize(createRequest),
            Encoding.UTF8,
            "application/json");

        var createResponse = await _client.PostAsync("/api/invoices", createContent);
        createResponse.EnsureSuccessStatusCode();

        var createResponseContent = await createResponse.Content.ReadAsStringAsync();
        var createdInvoice = JsonSerializer.Deserialize<Invoice>(createResponseContent, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        // Act - Issue the invoice
        var response = await _client.PostAsync($"/api/invoices/{createdInvoice!.Id}/issue", null);

        // Assert
        response.EnsureSuccessStatusCode();
        
        var responseContent = await response.Content.ReadAsStringAsync();
        var issuedInvoice = JsonSerializer.Deserialize<Invoice>(responseContent, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        issuedInvoice.Should().NotBeNull();
        issuedInvoice!.Status.Should().Be(InvoiceStatus.Issued);
    }

    [Fact]
    public async Task GetStats_WithAuthentication_ReturnsStatistics()
    {
        // Arrange
        await AuthenticateAsync();

        // Act
        var response = await _client.GetAsync("/api/invoices/stats");

        // Assert
        response.EnsureSuccessStatusCode();
        
        var responseContent = await response.Content.ReadAsStringAsync();
        var stats = JsonSerializer.Deserialize<InvoiceStatsDto>(responseContent, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        stats.Should().NotBeNull();
        stats!.TotalRevenue.Should().BeGreaterThanOrEqualTo(0);
        stats.UnpaidCount.Should().BeGreaterThanOrEqualTo(0);
        stats.PendingCount.Should().BeGreaterThanOrEqualTo(0);
        stats.FailedCount.Should().BeGreaterThanOrEqualTo(0);
    }

    public void Dispose()
    {
        _client?.Dispose();
        _factory?.Dispose();
        _context?.Dispose();
    }
}
