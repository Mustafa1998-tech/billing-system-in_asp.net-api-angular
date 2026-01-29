# Improved Billing System API Test Script
# Base URL for the API
$BASE_URL = "http://localhost:5000"

Write-Host "=== Improved Billing System API Testing ===" -ForegroundColor Green
Write-Host "Base URL: $BASE_URL" -ForegroundColor Yellow
Write-Host ""

# Function to make HTTP requests and display results
function Test-Endpoint {
    param(
        [string]$Method,
        [string]$Url,
        [string]$Body = $null,
        [string]$Token = $null,
        [string]$Description = ""
    )
    
    Write-Host "Testing: $Description" -ForegroundColor Cyan
    Write-Host "$Method $Url" -ForegroundColor White
    
    $headers = @{"Content-Type" = "application/json"}
    if ($Token) {
        $headers["Authorization"] = "Bearer $Token"
    }
    
    try {
        if ($Body) {
            $response = Invoke-RestMethod -Uri $Url -Method $Method -Headers $headers -Body $Body -ErrorAction Stop
        } else {
            $response = Invoke-RestMethod -Uri $Url -Method $Method -Headers $headers -ErrorAction Stop
        }
        
        Write-Host "Status: Success" -ForegroundColor Green
        $response | ConvertTo-Json -Depth 10 | Write-Host
        return $response
    } catch {
        Write-Host "Status: Error" -ForegroundColor Red
        Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Red
        if ($_.Exception.Response) {
            Write-Host "HTTP Status: $($_.Exception.Response.StatusCode)" -ForegroundColor Red
            try {
                $errorBody = $_.Exception.Response.GetResponseStream()
                $reader = New-Object System.IO.StreamReader($errorBody)
                $errorText = $reader.ReadToEnd()
                Write-Host "Error Details: $errorText" -ForegroundColor Red
            } catch {
                Write-Host "Could not read error details" -ForegroundColor Red
            }
        }
        return $null
    }
    
    Write-Host "=" * 60 -ForegroundColor Gray
    Write-Host ""
}

# 1. Test Root endpoint (new)
Test-Endpoint -Method "GET" -Url "$BASE_URL/" -Description "Root Endpoint with API Info"

# 2. Authentication Tests
Write-Host "=== Authentication Tests ===" -ForegroundColor Magenta

# Login as Admin
$adminLoginBody = @{
    Email = "admin@example.com"
    Password = "admin123"
} | ConvertTo-Json -Depth 10

$adminResponse = Test-Endpoint -Method "POST" -Url "$BASE_URL/api/auth/login" -Body $adminLoginBody -Description "Login as Admin"

$adminToken = $null
if ($adminResponse -and $adminResponse.token) {
    $adminToken = $adminResponse.token
    Write-Host "Admin Token obtained successfully" -ForegroundColor Green
} else {
    Write-Host "Failed to obtain admin token" -ForegroundColor Red
    exit 1
}

Write-Host ""

# 3. Invoice Workflow Tests
Write-Host "=== Invoice Workflow Tests ===" -ForegroundColor Magenta

# Create a new invoice
$createInvoiceBody = @{
    customerName = "Workflow Test Customer"
    customerEmail = "workflow@example.com"
    amount = 250.00
    dueDate = (Get-Date).AddDays(30).ToString("yyyy-MM-ddTHH:mm:ss")
    notes = "Invoice for workflow testing"
} | ConvertTo-Json -Depth 10

$newInvoice = Test-Endpoint -Method "POST" -Url "$BASE_URL/api/invoices" -Body $createInvoiceBody -Token $adminToken -Description "Create New Invoice"

$invoiceId = $null
$invoiceToken = $null

if ($newInvoice -and $newInvoice.id) {
    $invoiceId = $newInvoice.id
    $invoiceToken = $newInvoice.token
    Write-Host "Created Invoice ID: $invoiceId, Token: $invoiceToken" -ForegroundColor Green
} else {
    Write-Host "Failed to create invoice" -ForegroundColor Red
    exit 1
}

# Get the created invoice to check status
$invoiceDetails = Test-Endpoint -Method "GET" -Url "$BASE_URL/api/invoices/$invoiceId" -Token $adminToken -Description "Get Created Invoice Details"

if ($invoiceDetails) {
    Write-Host "Invoice Status: $($invoiceDetails.status) (0 = Draft)" -ForegroundColor Yellow
}

# Issue the invoice (only if status is Draft)
if ($invoiceDetails -and $invoiceDetails.status -eq 0) {
    $issuedInvoice = Test-Endpoint -Method "POST" -Url "$BASE_URL/api/invoices/$invoiceId/issue" -Token $adminToken -Description "Issue Invoice (Draft → Issued)"
    
    if ($issuedInvoice) {
        Write-Host "Invoice issued successfully. New Status: $($issuedInvoice.status) (1 = Issued)" -ForegroundColor Green
    }
} else {
    Write-Host "Skipping issue - invoice not in Draft status" -ForegroundColor Yellow
}

# Test payment with the invoice token
if ($invoiceToken) {
    $paymentIntentBody = @{
        invoiceToken = $invoiceToken
    } | ConvertTo-Json -Depth 10
    
    $paymentIntent = Test-Endpoint -Method "POST" -Url "$BASE_URL/api/payments/create-intent" -Body $paymentIntentBody -Description "Create Payment Intent with Valid Token"
    
    if ($paymentIntent) {
        Write-Host "Payment Intent created successfully" -ForegroundColor Green
        
        # Test mock payment
        $mockPaymentBody = @{
            invoiceToken = $invoiceToken
        } | ConvertTo-Json -Depth 10
        
        $mockPayment = Test-Endpoint -Method "POST" -Url "$BASE_URL/api/payments/mock-success" -Body $mockPaymentBody -Description "Mock Payment Success"
        
        if ($mockPayment) {
            Write-Host "Mock payment processed successfully" -ForegroundColor Green
            
            # Check invoice status after payment
            $updatedInvoice = Test-Endpoint -Method "GET" -Url "$BASE_URL/api/invoices/$invoiceId" -Token $adminToken -Description "Check Invoice Status After Payment"
            
            if ($updatedInvoice) {
                Write-Host "Invoice Status After Payment: $($updatedInvoice.status)" -ForegroundColor Green
            }
        }
    }
}

# Test public access with valid token
Test-Endpoint -Method "GET" -Url "$BASE_URL/api/invoices/token/$invoiceToken" -Description "Get Invoice by Valid Token (Public)"

# 4. Statistics and Reports
Write-Host "=== Statistics and Reports ===" -ForegroundColor Magenta

Test-Endpoint -Method "GET" -Url "$BASE_URL/api/invoices/stats" -Token $adminToken -Description "Get Invoice Statistics"

Test-Endpoint -Method "GET" -Url "$BASE_URL/api/invoices/revenue-chart?days=7" -Token $adminToken -Description "Get Revenue Chart (7 days)"

Test-Endpoint -Method "GET" -Url "$BASE_URL/api/payments/invoice/$invoiceId" -Token $adminToken -Description "Get Payments for Our Test Invoice"

# 5. Error Handling Tests
Write-Host "=== Error Handling Tests ===" -ForegroundColor Magenta

# Test with invalid invoice ID
Test-Endpoint -Method "GET" -Url "$BASE_URL/api/invoices/99999" -Token $adminToken -Description "Get Non-existent Invoice"

# Test with invalid token
Test-Endpoint -Method "GET" -Url "$BASE_URL/api/invoices/token/invalid-token-123" -Description "Get Invoice by Invalid Token"

# Test duplicate issue (should fail)
Test-Endpoint -Method "POST" -Url "$BASE_URL/api/invoices/$invoiceId/issue" -Token $adminToken -Description "Try to Issue Already Issued Invoice (Should Fail)"

Write-Host ""
Write-Host "=== Improved API Testing Complete ===" -ForegroundColor Green
Write-Host "Test Invoice ID: $invoiceId" -ForegroundColor Yellow
Write-Host "Test Invoice Token: $invoiceToken" -ForegroundColor Yellow
