namespace BillingSystem.API.Services;

public static class InvoiceStatusService
{
    public static string GetStatusName(int status)
    {
        return status switch
        {
            0 => "Draft",
            1 => "Issued", 
            2 => "Pending",
            3 => "Paid",
            4 => "Failed",
            5 => "Cancelled",
            _ => "Unknown"
        };
    }
}
