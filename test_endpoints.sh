#!/bin/bash

# Billing System API Test Script
# Base URL for the API
BASE_URL="http://localhost:5000"

echo "=== Billing System API Endpoint Testing ==="
echo "Base URL: $BASE_URL"
echo ""

# Function to test endpoints
test_endpoint() {
    local method="$1"
    local url="$2"
    local body="$3"
    local token="$4"
    local description="$5"
    
    echo "Testing: $description"
    echo "$method $url"
    
    headers="-H \"Content-Type: application/json\""
    if [ -n "$token" ]; then
        headers="$headers -H \"Authorization: Bearer $token\""
    fi
    
    if [ -n "$body" ]; then
        curl -s -w "\nHTTP Status: %{http_code}\n" -X "$method" $headers -d "$body" "$url"
    else
        curl -s -w "\nHTTP Status: %{http_code}\n" -X "$method" $headers "$url"
    fi
    
    echo ""
    echo "============================================================"
    echo ""
}

# 1. Test Health/Root endpoint
test_endpoint "GET" "$BASE_URL/" "" "" "Health Check / Root Endpoint"

# 2. Test Swagger endpoint
test_endpoint "GET" "$BASE_URL/swagger" "" "" "Swagger UI"

# 3. Authentication Tests
echo "=== Authentication Tests ==="

# Login as Admin
admin_login_body='{"email": "admin@example.com", "password": "admin123"}'
test_endpoint "POST" "$BASE_URL/api/auth/login" "$admin_login_body" "" "Login as Admin"

# Extract admin token
admin_response=$(curl -s -X POST -H "Content-Type: application/json" -d "$admin_login_body" "$BASE_URL/api/auth/login")
admin_token=$(echo "$admin_response" | grep -o '"token":"[^"]*"' | cut -d'"' -f4)

if [ -n "$admin_token" ]; then
    echo "Admin Token obtained: ${admin_token:0:20}..."
else
    echo "Failed to obtain admin token"
fi

# Login as Customer
customer_login_body='{"email": "customer@example.com", "password": "customer123"}'
test_endpoint "POST" "$BASE_URL/api/auth/login" "$customer_login_body" "" "Login as Customer"

# Extract customer token
customer_response=$(curl -s -X POST -H "Content-Type: application/json" -d "$customer_login_body" "$BASE_URL/api/auth/login")
customer_token=$(echo "$customer_response" | grep -o '"token":"[^"]*"' | cut -d'"' -f4)

if [ -n "$customer_token" ]; then
    echo "Customer Token obtained: ${customer_token:0:20}..."
else
    echo "Failed to obtain customer token"
fi

echo ""

# 4. Invoice Tests (require authentication)
echo "=== Invoice Tests ==="

if [ -n "$admin_token" ]; then
    # Get all invoices
    test_endpoint "GET" "$BASE_URL/api/invoices" "" "$admin_token" "Get All Invoices"
    
    # Create a new invoice
    create_invoice_body='{
        "customerName": "Test Customer",
        "customerEmail": "test@example.com",
        "amount": 150.00,
        "dueDate": "'$(date -d '+30 days' -Iseconds)'",
        "notes": "Test invoice created via API"
    }'
    test_endpoint "POST" "$BASE_URL/api/invoices" "$create_invoice_body" "$admin_token" "Create New Invoice"
    
    # Get invoice stats
    test_endpoint "GET" "$BASE_URL/api/invoices/stats" "" "$admin_token" "Get Invoice Statistics"
    
    # Get revenue chart (7 days)
    test_endpoint "GET" "$BASE_URL/api/invoices/revenue-chart?days=7" "" "$admin_token" "Get Revenue Chart (7 days)"
    
    # Get revenue chart (30 days)
    test_endpoint "GET" "$BASE_URL/api/invoices/revenue-chart?days=30" "" "$admin_token" "Get Revenue Chart (30 days)"
    
    # Try to get a specific invoice (assuming ID 1 exists)
    test_endpoint "GET" "$BASE_URL/api/invoices/1" "" "$admin_token" "Get Invoice by ID (1)"
    
    # Try to issue an invoice (assuming ID 1 exists)
    test_endpoint "POST" "$BASE_URL/api/invoices/1/issue" "" "$admin_token" "Issue Invoice (1)"
    
    # Try to cancel an invoice (assuming ID 1 exists)
    test_endpoint "POST" "$BASE_URL/api/invoices/1/cancel" "" "$admin_token" "Cancel Invoice (1)"
else
    echo "Skipping invoice tests - no admin token available"
fi

echo ""

# 5. Payment Tests
echo "=== Payment Tests ==="

# Test payment intent creation (no auth required)
payment_intent_body='{"invoiceToken": "sample-token-123"}'
test_endpoint "POST" "$BASE_URL/api/payments/create-intent" "$payment_intent_body" "" "Create Payment Intent"

# Test mock payment success (no auth required)
mock_payment_body='{"invoiceToken": "sample-token-123"}'
test_endpoint "POST" "$BASE_URL/api/payments/mock-success" "$mock_payment_body" "" "Mock Payment Success"

if [ -n "$admin_token" ]; then
    # Get payments by invoice ID (requires auth)
    test_endpoint "GET" "$BASE_URL/api/payments/invoice/1" "" "$admin_token" "Get Payments by Invoice ID (1)"
fi

echo ""

# 6. Test Unauthorized Access
echo "=== Unauthorized Access Tests ==="

# Try to access protected endpoints without token
test_endpoint "GET" "$BASE_URL/api/invoices" "" "" "Get All Invoices (No Token - Should Fail)"
test_endpoint "GET" "$BASE_URL/api/invoices/stats" "" "" "Get Invoice Stats (No Token - Should Fail)"
test_endpoint "GET" "$BASE_URL/api/payments/invoice/1" "" "" "Get Payments by Invoice (No Token - Should Fail)"

echo ""

# 7. Test Invalid Login
echo "=== Invalid Login Tests ==="

invalid_login_body='{"email": "invalid@example.com", "password": "wrongpassword"}'
test_endpoint "POST" "$BASE_URL/api/auth/login" "$invalid_login_body" "" "Invalid Login Attempt"

echo ""

# 8. Test Invoice by Token (public endpoint)
echo "=== Public Invoice Access Tests ==="

test_endpoint "GET" "$BASE_URL/api/invoices/token/sample-token-123" "" "" "Get Invoice by Token (Public)"

echo ""
echo "=== API Testing Complete ==="
echo "Note: Some tests may fail if the database is empty or if specific invoice IDs don't exist"
