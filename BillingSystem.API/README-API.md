# Billing System API

📄 **Professional Billing & Invoice Management API**

A comprehensive RESTful API for billing system management with secure authentication, invoice processing, payment handling, and detailed reporting capabilities.

## 🚀 Quick Start

### Prerequisites
- .NET 10.0 SDK
- SQL Server (LocalDB or SQL Server Express)
- PowerShell or Terminal

### Installation

1. **Clone the repository**
```bash
git clone <repository-url>
cd BillingSystem/BillingSystem.API
```

2. **Configure environment**
```bash
# Copy environment template
cp .env.example .env

# Edit environment variables (optional)
# DB_SERVER, DB_NAME, JWT_KEY, etc.
```

3. **Run the API**
```bash
dotnet run
```

4. **Access the API**
- **API Base URL:** http://localhost:5000
- **Swagger UI:** http://localhost:5000/swagger
- **API Documentation:** http://localhost:5000/api/documentation/endpoints

## 🔐 Authentication

### Default Credentials
- **Admin:** `admin@example.com` / `admin123`
- **Customer:** `customer@example.com` / `customer123`

### Get JWT Token
```bash
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@example.com","password":"admin123"}'
```

### Use Token
```bash
curl -X GET http://localhost:5000/api/invoices \
  -H "Authorization: Bearer YOUR_JWT_TOKEN"
```

## 📋 API Endpoints

### Authentication
| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| POST | `/api/auth/login` | User login | ❌ |

### Invoices
| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| GET | `/api/invoices` | Get all invoices | ✅ |
| GET | `/api/invoices/{id}` | Get invoice by ID | ✅ |
| GET | `/api/invoices/token/{token}` | Get invoice by token | ❌ |
| POST | `/api/invoices` | Create invoice | ✅ |
| POST | `/api/invoices/{id}/issue` | Issue invoice | ✅ |
| POST | `/api/invoices/{id}/cancel` | Cancel invoice | ✅ |
| GET | `/api/invoices/stats` | Get statistics | ✅ |
| GET | `/api/invoices/revenue-chart` | Get revenue chart | ✅ |

### Payments
| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| POST | `/api/payments/create-intent` | Create payment intent | ❌ |
| POST | `/api/payments/mock-success` | Mock payment | ❌ |
| GET | `/api/payments/invoice/{id}` | Get payments by invoice | ✅ |

### System
| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| GET | `/` | Health check | ❌ |
| GET | `/api/documentation/endpoints` | API documentation | ❌ |
| GET | `/api/documentation/status` | API status | ❌ |

## 🗄️ Database Schema

### Users Table
```sql
CREATE TABLE Users (
    Id INT PRIMARY KEY IDENTITY,
    Email NVARCHAR(255) UNIQUE NOT NULL,
    Name NVARCHAR(255) NOT NULL,
    PasswordHash NVARCHAR(255) NOT NULL,
    Role NVARCHAR(50) NOT NULL,
    CreatedAt DATETIME2 NOT NULL
);
```

### Invoices Table
```sql
CREATE TABLE Invoices (
    Id INT PRIMARY KEY IDENTITY,
    InvoiceNumber NVARCHAR(50) NOT NULL,
    CustomerName NVARCHAR(255) NOT NULL,
    CustomerEmail NVARCHAR(255) NOT NULL,
    Amount DECIMAL(18,2) NOT NULL,
    Status INT NOT NULL,
    DueDate DATETIME2 NOT NULL,
    CreatedAt DATETIME2 NOT NULL,
    PaidAt DATETIME2 NULL,
    Notes NVARCHAR(MAX) NULL,
    Token NVARCHAR(255) NOT NULL
);
```

### Payments Table
```sql
CREATE TABLE Payments (
    Id INT PRIMARY KEY IDENTITY,
    InvoiceId INT NOT NULL,
    Amount DECIMAL(18,2) NOT NULL,
    Status INT NOT NULL,
    TransactionId NVARCHAR(255) NULL,
    GatewayResponse NVARCHAR(MAX) NULL,
    CreatedAt DATETIME2 NOT NULL,
    CompletedAt DATETIME2 NULL
);
```

## 📊 Data Models

### Invoice Status
| Value | Status |
|-------|--------|
| 0 | Draft |
| 1 | Issued |
| 2 | Pending |
| 3 | Paid |
| 4 | Failed |
| 5 | Cancelled |

### Payment Status
| Value | Status |
|-------|--------|
| 0 | Pending |
| 1 | Processing |
| 2 | Succeeded |
| 3 | Failed |

## 🧪 Testing

### PowerShell Test Script
```powershell
# Run comprehensive API tests
.\test-api-improved.ps1
```

### Postman Collection
1. Import `Documentation/Postman-Collection.json`
2. Set environment variables
3. Run requests in order

### Manual Testing
```bash
# Test health check
curl http://localhost:5000/

# Test authentication
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@example.com","password":"admin123"}'

# Test with token
TOKEN="YOUR_JWT_TOKEN"
curl -X GET http://localhost:5000/api/invoices \
  -H "Authorization: Bearer $TOKEN"
```

## 🔧 Configuration

### Environment Variables
| Variable | Default | Description |
|----------|---------|-------------|
| `DB_SERVER` | localhost | Database server |
| `DB_NAME` | BillingSystem | Database name |
| `JWT_KEY` | Auto-generated | JWT signing key |
| `JWT_ISSUER` | BillingSystem | JWT issuer |
| `JWT_AUDIENCE` | BillingSystemUsers | JWT audience |
| `ALLOWED_ORIGINS` | http://localhost:4200 | CORS origins |

### appsettings.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=BillingSystem;TrustServerCertificate=true;Integrated Security=True;"
  },
  "Jwt": {
    "Key": "YourSuperSecretKeyThatIsAtLeast32CharactersLong!",
    "Issuer": "BillingSystem",
    "Audience": "BillingSystemUsers"
  },
  "AllowedOrigins": "http://localhost:4200"
}
```

## 🛡️ Security Features

- **JWT Authentication** with configurable expiration
- **Password Hashing** using BCrypt
- **CORS Configuration** for cross-origin requests
- **Input Validation** and model binding
- **SQL Injection Protection** through Entity Framework
- **HTTPS Ready** (configure in production)

## 📈 Features

### Core Functionality
- ✅ User authentication and authorization
- ✅ Invoice CRUD operations
- ✅ Payment processing and tracking
- ✅ Real-time statistics and reporting
- ✅ Public invoice access via tokens
- ✅ Role-based access control

### Advanced Features
- ✅ Invoice workflow (Draft → Issue → Pay)
- ✅ Payment intent creation
- ✅ Revenue charting and analytics
- ✅ Comprehensive error handling
- ✅ Detailed logging with Serilog
- ✅ Database migrations

## 🚀 Deployment

### Development
```bash
dotnet run
```

### Production
```bash
dotnet publish -c Release -o ./publish
```

### Docker (Coming Soon)
```dockerfile
# Dockerfile will be added in future version
```

## 📚 Documentation

- **[API Documentation](Documentation/API-Documentation.md)** - Complete API reference
- **[Postman Collection](Documentation/Postman-Collection.json)** - Ready-to-use collection
- **[Database Schema](#-database-schema)** - Database structure
- **[Testing Guide](#-testing)** - Testing procedures

## 🤝 Contributing

1. Fork the repository
2. Create feature branch
3. Commit changes
4. Push to branch
5. Create Pull Request

## 📝 License

This project is licensed under the MIT License.

## 🆘 Support

For support and questions:
- Check the [API Documentation](Documentation/API-Documentation.md)
- Review the [Testing Guide](#-testing)
- Check application logs in `logs/` directory
- Verify database connectivity

---

**Version:** 1.0.0  
**Last Updated:** January 30, 2026  
**Framework:** .NET 10.0  
**Database:** SQL Server
