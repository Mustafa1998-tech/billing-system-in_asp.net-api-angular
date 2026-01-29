using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BillingSystem.API.Models;
using BillingSystem.API.DTOs;
using BillingSystem.API.Services;

namespace BillingSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentsController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    [HttpPost("create-intent")]
    public async Task<ActionResult<PaymentIntentResponse>> CreatePaymentIntent([FromBody] PaymentIntentRequest request)
    {
        var response = await _paymentService.CreatePaymentIntentAsync(request);
        
        if (response == null)
        {
            return BadRequest(new { message = "Invalid invoice or already paid" });
        }

        return Ok(response);
    }

    [HttpGet("invoice/{invoiceId}")]
    [Authorize]
    public async Task<ActionResult<List<Payment>>> GetPaymentsByInvoice(int invoiceId)
    {
        var payments = await _paymentService.GetPaymentsByInvoiceIdAsync(invoiceId);
        return Ok(payments);
    }

    [HttpPost("mock-success")]
    public async Task<ActionResult> MockPaymentSuccess([FromBody] MockPaymentRequest request)
    {
        var success = await _paymentService.ProcessMockPaymentAsync(request.InvoiceToken);
        
        if (!success)
        {
            return BadRequest(new { message = "Payment processing failed" });
        }

        return Ok(new { message = "Payment successful" });
    }
}
