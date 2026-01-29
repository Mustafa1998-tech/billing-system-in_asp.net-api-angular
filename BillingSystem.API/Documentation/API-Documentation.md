# Billing System API Documentation

## Overview

The Billing System API provides comprehensive billing and invoice management capabilities with secure authentication, payment processing, and detailed reporting features.

**Base URL:** `http://localhost:5000`  
**API Version:** v1  
**Authentication:** JWT Bearer Token

## Authentication

### Login
Authenticate with the API to receive a JWT token for subsequent requests.

**Endpoint:** `POST /api/auth/login`

**Request Body:**
```json
{
  "email": "admin@example.com",
  "password": "admin123"
}
```

**Response:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "user": {
    "id": 1,
    "email": "admin@example.com",
    "name": "Admin User",
    "role": "Admin"
  }
}
```

**Default Credentials:**
- **Admin:** `admin@example.com` / `admin123`
- **Customer:** `customer@example.com` / `customer123`

### Authorization Header
Include the JWT token in all protected requests:
```
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

## Invoice Management

### Get All Invoices
Retrieve all invoices (Admin only).

**Endpoint:** `GET /api/invoices`  
**Authorization:** Required

**Response:**
```json
[
  {
    "id": 1,
    "invoiceNumber": "#123",
    "customerName": "John Doe",
    "customerEmail": "john@example.com",
    "amount": 150.00,
    "status": 3,
    "dueDate": "2026-02-28T23:44:20",
    "createdAt": "2026-01-29T20:44:20.261509",
    "paidAt": "2026-01-29T20:51:19.8685222",
    "notes": "Web development services",
    "token": "35a77d29-3cf0-4265-b90f-e97dbf9ebe68",
    "payments": [...]
  }
]
```

### Get Invoice by ID
Retrieve a specific invoice by ID.

**Endpoint:** `GET /api/invoices/{id}`  
**Authorization:** Required

**Path Parameters:**
- `id` (integer): Invoice ID

### Get Invoice by Token
Retrieve invoice using public token (no authentication required).

**Endpoint:** `GET /api/invoices/token/{token}`  
**Authorization:** Not Required

**Path Parameters:**
- `token` (string): Public invoice token

### Create Invoice
Create a new invoice.

**Endpoint:** `POST /api/invoices`  
**Authorization:** Required

**Request Body:**
```json
{
  "customerName": "Test Customer",
  "customerEmail": "test@example.com",
  "amount": 250.00,
  "dueDate": "2026-02-28T23:51:19",
  "notes": "Consulting services"
}
```

**Response:**
```json
{
  "id": 3,
  "invoiceNumber": "#125",
  "customerName": "Test Customer",
  "customerEmail": "test@example.com",
  "amount": 250.00,
  "status": 0,
  "dueDate": "2026-02-28T23:51:19",
  "createdAt": "2026-01-29T20:51:19.5364802",
  "paidAt": null,
  "notes": "Consulting services",
  "token": "f5d319e8-d9b0-4275-9558-6b3cd23493d4",
  "payments": []
}
```

### Issue Invoice
Change invoice status from Draft to Issued.

**Endpoint:** `POST /api/invoices/{id}/issue`  
**Authorization:** Required

**Path Parameters:**
- `id` (integer): Invoice ID

### Cancel Invoice
Cancel an invoice.

**Endpoint:** `POST /api/invoices/{id}/cancel`  
**Authorization:** Required

**Path Parameters:**
- `id` (integer): Invoice ID

## Invoice Statistics

### Get Invoice Statistics
Retrieve comprehensive invoice statistics.

**Endpoint:** `GET /api/invoices/stats`  
**Authorization:** Required

**Response:**
```json
{
  "totalRevenue": 400.00,
  "unpaidCount": 0,
  "pendingCount": 0,
  "failedCount": 0
}
```

### Get Revenue Chart
Get revenue data for charting.

**Endpoint:** `GET /api/invoices/revenue-chart?days={days}`  
**Authorization:** Required

**Query Parameters:**
- `days` (integer, optional): Number of days to include (default: 7)

**Response:**
```json
{
  "labels": ["Jan 23", "Jan 24", "Jan 25", "Jan 26", "Jan 27", "Jan 28", "Jan 29"],
  "values": [0, 0, 0, 0, 0, 0, 250.0]
}
```

## Payment Processing

### Create Payment Intent
Create a payment intent for an invoice.

**Endpoint:** `POST /api/payments/create-intent`  
**Authorization:** Not Required

**Request Body:**
```json
{
  "invoiceToken": "f5d319e8-d9b0-4275-9558-6b3cd23493d4"
}
```

**Response:**
```json
{
  "paymentIntentId": "pi_6ba2c520e87e434fb5c2d7091283e72f",
  "clientSecret": "pi_8742016a52bb470a9cf448d78d48e91e_secret",
  "amount": 250.0
}
```

### Mock Payment Success
Process a mock payment (for testing).

**Endpoint:** `POST /api/payments/mock-success`  
**Authorization:** Not Required

**Request Body:**
```json
{
  "invoiceToken": "f5d319e8-d9b0-4275-9558-6b3cd23493d4"
}
```

**Response:**
```json
{
  "message": "Payment successful"
}
```

### Get Payments by Invoice
Retrieve all payments for a specific invoice.

**Endpoint:** `GET /api/payments/invoice/{invoiceId}`  
**Authorization:** Required

**Path Parameters:**
- `invoiceId` (integer): Invoice ID

**Response:**
```json
[
  {
    "id": 1,
    "invoiceId": 3,
    "amount": 250.0,
    "status": 2,
    "transactionId": "txn_e1adcb2969fe4fa9ae5bacb9e5c985b4",
    "gatewayResponse": null,
    "createdAt": "2026-01-29T20:51:19.7219914",
    "completedAt": "2026-01-29T20:51:19.8684885"
  }
]
```

## Data Models

### Invoice Status
| Value | Status | Description |
|-------|--------|-------------|
| 0 | Draft | Invoice is a draft |
| 1 | Issued | Invoice has been issued |
| 2 | Pending | Payment is pending |
| 3 | Paid | Invoice has been paid |
| 4 | Failed | Payment failed |
| 5 | Cancelled | Invoice is cancelled |

### Payment Status
| Value | Status | Description |
|-------|--------|-------------|
| 0 | Pending | Payment is pending |
| 1 | Processing | Payment is being processed |
| 2 | Succeeded | Payment succeeded |
| 3 | Failed | Payment failed |

### User Roles
- **Admin**: Full access to all features
- **Customer**: Limited access to own invoices

## Error Responses

### 400 Bad Request
```json
{
  "message": "Invalid invoice or already paid"
}
```

### 401 Unauthorized
```json
{
  "message": "Invalid email or password"
}
```

### 404 Not Found
```json
{
  "message": "Invoice not found"
}
```

### 500 Internal Server Error
```json
{
  "message": "An error occurred while processing your request"
}
```

## Rate Limiting
- No rate limiting currently implemented
- Consider implementing for production use

## CORS
The API supports Cross-Origin Resource Sharing (CORS) with the following origins:
- `http://localhost:4200` (Angular development server)
- `file://` (for local testing)

## Testing

### PowerShell Test Script
```powershell
# Login as admin
$response = Invoke-RestMethod -Uri "http://localhost:5000/api/auth/login" -Method POST -Headers @{"Content-Type"="application/json"} -Body '{"email":"admin@example.com","password":"admin123"}'
$token = $response.token

# Create invoice
Invoke-RestMethod -Uri "http://localhost:5000/api/invoices" -Method POST -Headers @{"Content-Type"="application/json"; "Authorization"="Bearer $token"} -Body '{"customerName":"Test Customer","customerEmail":"test@example.com","amount":150.00,"dueDate":"2026-02-28T23:44:20","notes":"Test invoice"}'
```

### curl Test Script
```bash
# Login
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@example.com","password":"admin123"}'

# Get invoices (with token)
curl -X GET http://localhost:5000/api/invoices \
  -H "Authorization: Bearer YOUR_TOKEN_HERE"
```

## Development

### Running the API
```bash
cd BillingSystem.API
dotnet run
```

### Database
- **Server:** localhost
- **Database:** BillingSystem
- **Authentication:** Windows Authentication

### Environment Variables
- `DB_SERVER`: Database server (default: localhost)
- `DB_NAME`: Database name (default: BillingSystem)
- `JWT_KEY`: JWT signing key
- `JWT_ISSUER`: JWT issuer (default: BillingSystem)
- `JWT_AUDIENCE`: JWT audience (default: BillingSystemUsers)
- `ALLOWED_ORIGINS`: Comma-separated list of allowed CORS origins

## Support

For API support and issues:
- Check the application logs in the `logs/` directory
- Verify database connectivity
- Check JWT token validity
- Review CORS configuration

---

**Last Updated:** January 30, 2026  
**Version:** 1.0.0
