# Billing System API Test Script
# Base URL for the API
$BASE_URL = "http://localhost:5000"

Write-Host "=== Billing System API Endpoint Testing ===" -ForegroundColor Green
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
    }
    
    Write-Host "=" * 60 -ForegroundColor Gray
    Write-Host ""
}

# 1. Test Health/Root endpoint
Test-Endpoint -Method "GET" -Url "$BASE_URL/" -Description "Health Check / Root Endpoint"

# 2. Test Swagger endpoint
Test-Endpoint -Method "GET" -Url "$BASE_URL/swagger" -Description "Swagger UI"

# 3. Authentication Tests
Write-Host "=== Authentication Tests ===" -ForegroundColor Magenta

# Login as Admin
$adminLoginBody = @{
    Email = "admin@example.com"
    Password = "admin123"
} | ConvertTo-Json -Depth 10

Test-Endpoint -Method "POST" -Url "$BASE_URL/api/auth/login" -Body $adminLoginBody -Description "Login as Admin"

# Store admin token for subsequent requests
$adminResponse = try {
    Invoke-RestMethod -Uri "$BASE_URL/api/auth/login" -Method POST -Headers @{"Content-Type" = "application/json"} -Body $adminLoginBody -ErrorAction Stop
} catch {
    $null
}

$adminToken = $null
if ($adminResponse -and $adminResponse.token) {
    $adminToken = $adminResponse.token
    Write-Host "Admin Token obtained successfully" -ForegroundColor Green
} else {
    Write-Host "Failed to obtain admin token" -ForegroundColor Red
}

# Login as Customer
$customerLoginBody = @{
    Email = "customer@example.com"
    Password = "customer123"
} | ConvertTo-Json -Depth 10

Test-Endpoint -Method "POST" -Url "$BASE_URL/api/auth/login" -Body $customerLoginBody -Description "Login as Customer"

# Store customer token
$customerResponse = try {
    Invoke-RestMethod -Uri "$BASE_URL/api/auth/login" -Method POST -Headers @{"Content-Type" = "application/json"} -Body $customerLoginBody -ErrorAction Stop
} catch {
    $null
}

$customerToken = $null
if ($customerResponse -and $customerResponse.token) {
    $customerToken = $customerResponse.token
    Write-Host "Customer Token obtained successfully" -ForegroundColor Green
} else {
    Write-Host "Failed to obtain customer token" -ForegroundColor Red
}

Write-Host ""

# 4. Invoice Tests (require authentication)
Write-Host "=== Invoice Tests ===" -ForegroundColor Magenta

if ($adminToken) {
    # Get all invoices
    Test-Endpoint -Method "GET" -Url "$BASE_URL/api/invoices" -Token $adminToken -Description "Get All Invoices"
    
    # Create a new invoice
    $createInvoiceBody = @{
        customerName = "Test Customer"
        customerEmail = "test@example.com"
        amount = 150.00
        dueDate = (Get-Date).AddDays(30).ToString("yyyy-MM-ddTHH:mm:ss")
        notes = "Test invoice created via API"
    } | ConvertTo-Json -Depth 10
    
    Test-Endpoint -Method "POST" -Url "$BASE_URL/api/invoices" -Body $createInvoiceBody -Token $adminToken -Description "Create New Invoice"
    
    # Get invoice stats
    Test-Endpoint -Method "GET" -Url "$BASE_URL/api/invoices/stats" -Token $adminToken -Description "Get Invoice Statistics"
    
    # Get revenue chart (7 days)
    Test-Endpoint -Method "GET" -Url "$BASE_URL/api/invoices/revenue-chart?days=7" -Token $adminToken -Description "Get Revenue Chart (7 days)"
    
    # Get revenue chart (30 days)
    Test-Endpoint -Method "GET" -Url "$BASE_URL/api/invoices/revenue-chart?days=30" -Token $adminToken -Description "Get Revenue Chart (30 days)"
    
    # Try to get a specific invoice (assuming ID 1 exists)
    Test-Endpoint -Method "GET" -Url "$BASE_URL/api/invoices/1" -Token $adminToken -Description "Get Invoice by ID (1)"
    
    # Try to issue an invoice (assuming ID 1 exists)
    Test-Endpoint -Method "POST" -Url "$BASE_URL/api/invoices/1/issue" -Token $adminToken -Description "Issue Invoice (1)"
    
    # Try to cancel an invoice (assuming ID 1 exists)
    Test-Endpoint -Method "POST" -Url "$BASE_URL/api/invoices/1/cancel" -Token $adminToken -Description "Cancel Invoice (1)"
} else {
    Write-Host "Skipping invoice tests - no admin token available" -ForegroundColor Yellow
}

Write-Host ""

# 5. Payment Tests
Write-Host "=== Payment Tests ===" -ForegroundColor Magenta

# Test payment intent creation (no auth required)
$paymentIntentBody = @{
    invoiceToken = "sample-token-123"
} | ConvertTo-Json -Depth 10

Test-Endpoint -Method "POST" -Url "$BASE_URL/api/payments/create-intent" -Body $paymentIntentBody -Description "Create Payment Intent"

# Test mock payment success (no auth required)
$mockPaymentBody = @{
    invoiceToken = "sample-token-123"
} | ConvertTo-Json -Depth 10

Test-Endpoint -Method "POST" -Url "$BASE_URL/api/payments/mock-success" -Body $mockPaymentBody -Description "Mock Payment Success"

if ($adminToken) {
    # Get payments by invoice ID (requires auth)
    Test-Endpoint -Method "GET" -Url "$BASE_URL/api/payments/invoice/1" -Token $adminToken -Description "Get Payments by Invoice ID (1)"
}

Write-Host ""

# 6. Test Unauthorized Access
Write-Host "=== Unauthorized Access Tests ===" -ForegroundColor Magenta

# Try to access protected endpoints without token
Test-Endpoint -Method "GET" -Url "$BASE_URL/api/invoices" -Description "Get All Invoices (No Token - Should Fail)"
Test-Endpoint -Method "GET" -Url "$BASE_URL/api/invoices/stats" -Description "Get Invoice Stats (No Token - Should Fail)"
Test-Endpoint -Method "GET" -Url "$BASE_URL/api/payments/invoice/1" -Description "Get Payments by Invoice (No Token - Should Fail)"

Write-Host ""

# 7. Test Invalid Login
Write-Host "=== Invalid Login Tests ===" -ForegroundColor Magenta

$invalidLoginBody = @{
    Email = "invalid@example.com"
    Password = "wrongpassword"
} | ConvertTo-Json -Depth 10

Test-Endpoint -Method "POST" -Url "$BASE_URL/api/auth/login" -Body $invalidLoginBody -Description "Invalid Login Attempt"

Write-Host ""

# 8. Test Invoice by Token (public endpoint)
Write-Host "=== Public Invoice Access Tests ===" -ForegroundColor Magenta

Test-Endpoint -Method "GET" -Url "$BASE_URL/api/invoices/token/sample-token-123" -Description "Get Invoice by Token (Public)"

Write-Host ""
Write-Host "=== API Testing Complete ===" -ForegroundColor Green
Write-Host "Note: Some tests may fail if the database is empty or if specific invoice IDs don't exist" -ForegroundColor Yellow
