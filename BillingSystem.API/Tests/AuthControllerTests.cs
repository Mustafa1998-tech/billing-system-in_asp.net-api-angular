using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Moq;
using Xunit;
using FluentAssertions;
using BillingSystem.API.Controllers;
using BillingSystem.API.DTOs;
using BillingSystem.API.Services;
using BillingSystem.API.Models;
using Microsoft.EntityFrameworkCore;

namespace BillingSystem.API.Tests;

public class AuthControllerTests
{
    private readonly Mock<IAuthService> _mockAuthService;
    private readonly AuthController _controller;

    public AuthControllerTests()
    {
        _mockAuthService = new Mock<IAuthService>();
        _controller = new AuthController(_mockAuthService.Object);
    }

    [Fact]
    public async Task Login_WithValidCredentials_ReturnsOkResult()
    {
        // Arrange
        var loginRequest = new LoginRequest("admin@example.com", "admin123");
        var expectedResponse = new LoginResponse("test-token", new UserDto(1, "admin@example.com", "Admin", "Admin"));
        
        _mockAuthService.Setup(x => x.LoginAsync(loginRequest))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.Login(loginRequest);

        // Assert
        // Should return OkObjectResult
        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult.Value.Should().BeEquivalentTo(expectedResponse);
    }

    [Fact]
    public async Task Login_WithInvalidCredentials_ReturnsUnauthorized()
    {
        // Arrange
        var loginRequest = new LoginRequest("invalid@example.com", "wrongpassword");
        
        _mockAuthService.Setup(x => x.LoginAsync(loginRequest))
            .ReturnsAsync((LoginResponse?)null);

        // Act
        var result = await _controller.Login(loginRequest);

        // Assert
        // Should return UnauthorizedObjectResult
        var unauthorizedResult = result.Result as UnauthorizedObjectResult;
        unauthorizedResult.Should().NotBeNull();
        unauthorizedResult.Value.Should().BeEquivalentTo(new { message = "Invalid email or password" });
    }

    [Fact]
    public async Task Login_WithNullRequest_ReturnsBadRequest()
    {
        // Act
        var result = await _controller.Login(null!);

        // Assert
        result.Should().BeOfType<BadRequestResult>();
    }
}
