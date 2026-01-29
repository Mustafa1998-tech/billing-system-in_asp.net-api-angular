using BillingSystem.API.Models;

namespace BillingSystem.API.State;

public class InvoiceStateResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public InvoiceStatus? NewStatus { get; set; }
    
    public static InvoiceStateResult Successful(string message, InvoiceStatus? newStatus = null)
    {
        return new InvoiceStateResult
        {
            Success = true,
            Message = message,
            NewStatus = newStatus
        };
    }
    
    public static InvoiceStateResult Failed(string message)
    {
        return new InvoiceStateResult
        {
            Success = false,
            Message = message
        };
    }
}
