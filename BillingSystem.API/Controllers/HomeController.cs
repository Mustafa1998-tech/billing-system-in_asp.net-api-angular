using Microsoft.AspNetCore.Mvc;

namespace BillingSystem.API.Controllers;

[ApiController]
[Route("/")]
public class HomeController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new { 
            message = "Billing System API is running!",
            version = "1.0.0",
            status = "Active",
            endpoints = new
            {
                swagger = "/swagger",
                invoices = "/api/invoices",
                payments = "/api/payments",
                auth = "/api/auth/login"
            }
        });
    }
}
