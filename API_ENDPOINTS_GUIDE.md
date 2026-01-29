# Billing System API Endpoints Testing Guide

## Base URL
```
http://localhost:5000
```

## Authentication
### Login (Get Token)
```bash
# Admin Login
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email": "admin@example.com", "password": "admin123"}'

# Customer Login
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email": "customer@example.com", "password": "customer123"}'
```

## Invoice Endpoints (Require Authentication)
### Get All Invoices
```bash
curl -X GET http://localhost:5000/api/invoices \
  -H "Authorization: Bearer YOUR_TOKEN_HERE"
```

### Get Invoice by ID
```bash
curl -X GET http://localhost:5000/api/invoices/1 \
  -H "Authorization: Bearer YOUR_TOKEN_HERE"
```

### Create New Invoice
```bash
curl -X POST http://localhost:5000/api/invoices \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_TOKEN_HERE" \
  -d '{
    "customerName": "Test Customer",
    "customerEmail": "test@example.com",
    "amount": 150.00,
    "dueDate": "2026-02-28T23:44:20",
    "notes": "Test invoice created via API"
  }'
```

### Issue Invoice
```bash
curl -X POST http://localhost:5000/api/invoices/1/issue \
  -H "Authorization: Bearer YOUR_TOKEN_HERE"
```

### Cancel Invoice
```bash
curl -X POST http://localhost:5000/api/invoices/1/cancel \
  -H "Authorization: Bearer YOUR_TOKEN_HERE"
```

### Get Invoice Statistics
```bash
curl -X GET http://localhost:5000/api/invoices/stats \
  -H "Authorization: Bearer YOUR_TOKEN_HERE"
```

### Get Revenue Chart
```bash
# Last 7 days
curl -X GET "http://localhost:5000/api/invoices/revenue-chart?days=7" \
  -H "Authorization: Bearer YOUR_TOKEN_HERE"

# Last 30 days
curl -X GET "http://localhost:5000/api/invoices/revenue-chart?days=30" \
  -H "Authorization: Bearer YOUR_TOKEN_HERE"
```

## Payment Endpoints
### Create Payment Intent (No Auth Required)
```bash
curl -X POST http://localhost:5000/api/payments/create-intent \
  -H "Content-Type: application/json" \
  -d '{"invoiceToken": "YOUR_INVOICE_TOKEN"}'
```

### Mock Payment Success (No Auth Required)
```bash
curl -X POST http://localhost:5000/api/payments/mock-success \
  -H "Content-Type: application/json" \
  -d '{"invoiceToken": "YOUR_INVOICE_TOKEN"}'
```

### Get Payments by Invoice (Requires Auth)
```bash
curl -X GET http://localhost:5000/api/payments/invoice/1 \
  -H "Authorization: Bearer YOUR_TOKEN_HERE"
```

## Public Endpoints
### Get Invoice by Token (No Auth Required)
```bash
curl -X GET http://localhost:5000/api/invoices/token/YOUR_INVOICE_TOKEN
```

## Utility Endpoints
### Health Check
```bash
curl -X GET http://localhost:5000/
```

### Swagger UI
```bash
# Open in browser
http://localhost:5000/swagger
```

## Test Results Summary

✅ **Working Endpoints:**
- Authentication (Admin/Customer login)
- Invoice CRUD operations
- Invoice statistics and charts
- Authorization (protected endpoints properly secured)
- Public invoice access by token

⚠️ **Expected Failures:**
- Payment endpoints with invalid tokens (need valid invoice tokens)
- Unauthorized access to protected endpoints (correctly returns 401)
- Invalid login attempts (correctly returns 401)

## Invoice Status Codes
- `0`: Draft
- `1`: Issued
- `2`: Paid
- `3`: Overdue
- `4`: Failed
- `5`: Cancelled

## Usage Tips
1. First login to get a JWT token
2. Use the token in the Authorization header for protected endpoints
3. Create an invoice to get a valid invoice token for payment testing
4. Check the Swagger UI at `http://localhost:5000/swagger` for interactive testing
