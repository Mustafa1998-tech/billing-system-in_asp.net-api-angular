using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BillingSystem.API.Models;
using BillingSystem.API.DTOs;
using BillingSystem.API.Services;

namespace BillingSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InvoicesController : ControllerBase
{
    private readonly IInvoiceService _invoiceService;

    public InvoicesController(IInvoiceService invoiceService)
    {
        _invoiceService = invoiceService;
    }

    [HttpGet]
    [Authorize]
    public async Task<ActionResult<List<Invoice>>> GetInvoices()
    {
        var invoices = await _invoiceService.GetAllInvoicesAsync();
        return Ok(invoices);
    }

    [HttpGet("{id}")]
    [Authorize]
    public async Task<ActionResult<Invoice>> GetInvoice(int id)
    {
        var invoice = await _invoiceService.GetInvoiceByIdAsync(id);
        
        if (invoice == null)
        {
            return NotFound();
        }

        return Ok(invoice);
    }

    [HttpGet("token/{token}")]
    public async Task<ActionResult<Invoice>> GetInvoiceByToken(string token)
    {
        var invoice = await _invoiceService.GetInvoiceByTokenAsync(token);
        
        if (invoice == null)
        {
            return NotFound();
        }

        return Ok(invoice);
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<Invoice>> CreateInvoice([FromBody] CreateInvoiceRequest request)
    {
        var invoice = await _invoiceService.CreateInvoiceAsync(request);
        return CreatedAtAction(nameof(GetInvoice), new { id = invoice.Id }, invoice);
    }

    [HttpPost("{id}/issue")]
    [Authorize]
    public async Task<ActionResult<Invoice>> IssueInvoice(int id)
    {
        var invoice = await _invoiceService.IssueInvoiceAsync(id);
        
        if (invoice == null)
        {
            return BadRequest(new { message = "Cannot issue this invoice" });
        }

        return Ok(invoice);
    }

    [HttpPost("{id}/cancel")]
    [Authorize]
    public async Task<ActionResult<Invoice>> CancelInvoice(int id)
    {
        var invoice = await _invoiceService.CancelInvoiceAsync(id);
        
        if (invoice == null)
        {
            return BadRequest(new { message = "Cannot cancel this invoice" });
        }

        return Ok(invoice);
    }

    [HttpGet("stats")]
    [Authorize]
    public async Task<ActionResult<InvoiceStatsDto>> GetStats()
    {
        var stats = await _invoiceService.GetStatsAsync();
        return Ok(stats);
    }

    [HttpGet("revenue-chart")]
    [Authorize]
    public async Task<ActionResult<RevenueChartDto>> GetRevenueChart([FromQuery] int days = 7)
    {
        var chartData = await _invoiceService.GetRevenueChartAsync(days);
        return Ok(chartData);
    }
}
