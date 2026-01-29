# 💳 Billing System - Full Stack Application

A professional billing and payment management system built with **Angular 17** and **.NET 10**, featuring enterprise-grade architecture with design patterns, SQL Server database, and comprehensive payment processing.

---

## 🎯 Features

### Admin Features
- ✅ **Advanced Dashboard** with real-time KPIs and analytics
- ✅ **Revenue Analytics** with customizable date ranges
- ✅ **Advanced Invoice Management** (Create, Issue, Cancel, Search, Filter)
- ✅ **Multi-Payment Gateway Support** (Mock, Stripe, extensible)
- ✅ **Comprehensive Payment History** with metrics
- ✅ **Advanced Search & Filtering** (by status, customer, date range, amount)
- ✅ **Overdue Invoice Tracking** and management
- ✅ **Real-time Notifications** and audit logging

### Customer Features
- ✅ **Secure Invoice Viewing** via tokenized links
- ✅ **Multiple Payment Options** with strategy pattern
- ✅ **Payment Status Tracking** in real-time
- ✅ **Email Notifications** (Observer pattern implementation)
- ✅ **Mobile-Responsive** payment interface

### Technical Features
- ✅ **Enterprise Architecture** with 6 design patterns
- ✅ **SQL Server Database** with Windows Authentication
- ✅ **Environment-Based Configuration** with .env files
- ✅ **Repository & Unit of Work** patterns for data access
- ✅ **State Pattern** for invoice status management
- ✅ **Strategy Pattern** for payment processing
- ✅ **Observer Pattern** for notifications
- ✅ **Factory Pattern** for object creation
- ✅ **LINQ Extensions** for advanced queries
- ✅ **JWT Authentication** with secure token management
- ✅ **Comprehensive Logging** with Serilog
- ✅ **Swagger Documentation** with full API coverage
- ✅ **CORS Configuration** for frontend integration
- ✅ **Complete API Documentation** with OpenAPI 3.0
- ✅ **Postman Collection** for testing
- ✅ **CI/CD Pipeline** with GitHub Actions

---

## 🚀 Getting Started

### Prerequisites
- **Node.js** 18+ and npm
- **.NET 10 SDK**
- **Angular CLI**: `npm install -g @angular/cli`
- **SQL Server** with Windows Authentication
- **Git** for version control

### Backend Setup
```bash
cd BillingSystem.API
cp .env.example .env
# Edit .env with your configuration
dotnet restore
dotnet ef database update
dotnet run
```

**Backend:** `http://localhost:5000`  
**Swagger UI:** `http://localhost:5000/swagger`  
**API Documentation:** `http://localhost:5000/api/documentation/endpoints`

### Frontend Setup
```bash
cd billing-system-ui
cp .env.example .env
# Edit .env with your API URL
npm install
ng serve
```

**Frontend:** `http://localhost:4200`

---

## 🔐 Default Login Credentials

```
Admin Account:
Email: admin@example.com
Password: admin123

Customer Account:
Email: customer@example.com
Password: customer123
```

---

## 📚 API Documentation

### Interactive Documentation
- **Swagger UI:** `http://localhost:5000/swagger`
- **API Endpoints:** `http://localhost:5000/api/documentation/endpoints`
- **API Status:** `http://localhost:5000/api/documentation/status`

### Documentation Files
- **[Complete API Reference](BillingSystem.API/Documentation/API-Documentation.md)** - Comprehensive API documentation
- **[Postman Collection](BillingSystem.API/Documentation/Postman-Collection.json)** - Ready-to-use testing collection
- **[OpenAPI 3.0 Spec](BillingSystem.API/Documentation/OpenAPI-Spec.yaml)** - Standard API specification
- **[API README](BillingSystem.API/README-API.md)** - API-specific documentation

### Quick API Testing
```bash
# PowerShell test script
.\BillingSystem.API\test-api-improved.ps1

# Bash test script
./BillingSystem.API/test_endpoints.sh

# Manual curl test
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@example.com","password":"admin123"}'
```

---

## 🔌 Key API Endpoints

### Authentication
- `POST /api/auth/login` - JWT authentication

### Invoices
- `GET /api/invoices` - Get all invoices
- `POST /api/invoices` - Create invoice
- `GET /api/invoices/{id}` - Get invoice by ID
- `GET /api/invoices/token/{token}` - Get invoice by token (public)
- `POST /api/invoices/{id}/issue` - Issue invoice
- `POST /api/invoices/{id}/cancel` - Cancel invoice
- `GET /api/invoices/stats` - Get statistics
- `GET /api/invoices/revenue-chart` - Get revenue analytics

### Payments
- `POST /api/payments/create-intent` - Create payment intent
- `POST /api/payments/mock-success` - Mock payment for testing
- `GET /api/payments/invoice/{id}` - Get payments by invoice

### Documentation
- `GET /api/documentation/endpoints` - Complete API documentation
- `GET /api/documentation/status` - API status and health check

---

## 🎯 How It Works

### Invoice Flow (State Pattern)
1. **Admin creates invoice** → Status: `Draft`
2. **Admin issues invoice** → Status: `Issued` (Observer pattern notification)
3. **Customer opens invoice link** → Public page
4. **Customer selects payment method** → Strategy pattern selection
5. **Payment processed** → Status: `Paid` or `Failed`
6. **Notifications sent** → Observer pattern email + audit logging

---

## 🔒 Security Features

- ✅ **JWT Token Authentication** with secure validation
- ✅ **Password Hashing** with BCrypt
- ✅ **Environment Variables** for secrets management
- ✅ **CORS Configuration** for frontend integration
- ✅ **Secure Invoice Tokens** (UUID-based)
- ✅ **Protected API Endpoints** with authorization
- ✅ **Input Validation** and sanitization
- ✅ **Audit Logging** for all operations
- ✅ **SQL Injection Protection** with Entity Framework

---

## 🧪 Testing

### API Testing
- **PowerShell Scripts:** `test-api.ps1`, `test-api-improved.ps1`
- **Bash Scripts:** `test_endpoints.sh`
- **Postman Collection:** Ready-to-use collection
- **Manual Testing:** curl commands and browser testing

---

## 🚀 CI/CD Pipeline

### GitHub Actions
- **Automated Testing** on pull requests
- **Code Quality** checks with SonarCloud
- **Security Scanning** with Trivy
- **Automated Deployment** to staging
- **Release Management** with semantic versioning

---

## 📝 Future Enhancements

### Planned Features
- [ ] **Real-time Updates** with SignalR
- [ ] **Advanced Analytics** with Power BI integration
- [ ] **Multi-currency Support** with exchange rates
- [ ] **Subscription Billing** with recurring invoices
- [ ] **Customer Portal** with self-service features
- [ ] **PDF Generation** with custom templates
- [ ] **Mobile App** with React Native
- [ ] **API Rate Limiting** with throttling
- [ ] **Data Export** with Excel/CSV support
- [ ] **Advanced Reporting** with scheduled reports

---

## 📚 Documentation

### API Documentation
- **[Complete API Reference](BillingSystem.API/Documentation/API-Documentation.md)** - Comprehensive API documentation
- **[Postman Collection](BillingSystem.API/Documentation/Postman-Collection.json)** - Ready-to-use collection
- **[OpenAPI 3.0 Spec](BillingSystem.API/Documentation/OpenAPI-Spec.yaml)** - Standard API specification
- **[API README](BillingSystem.API/README-API.md)** - API-specific documentation

### Project Documentation
- **[Design Patterns Summary](DESIGN_PATTERNS_SUMMARY.md)** - Complete pattern documentation
- **[Environment Configuration](ENVIRONMENT_CONFIGURATION.md)** - Environment setup guide
- **[Frontend Update Summary](FRONTEND_UPDATE_SUMMARY.md)** - Frontend enhancements
- **[API Endpoints Guide](API_ENDPOINTS_GUIDE.md)** - Quick API reference
- **[Testing Guide](TESTING_GUIDE.md)** - Comprehensive testing procedures

---

## 🚀 Quick Start Commands

```bash
# Backend
cd BillingSystem.API
cp .env.example .env
# Edit .env with your configuration
dotnet restore
dotnet ef database update
dotnet run

# Frontend (new terminal)
cd billing-system-ui
cp .env.example .env
# Edit .env with your API URL
npm install
ng serve

# API Testing (optional)
cd BillingSystem.API
.\test-api-improved.ps1
```

---

**Version**: 2.1  
**Last Updated**: January 30, 2026  
**Architecture**: Enterprise Design Patterns  
**Database**: SQL Server  
**Framework**: .NET 10 & Angular 17  
**Documentation**: Complete API & Project Docs  
**Testing**: Comprehensive Test Suite  
**CI/CD**: GitHub Actions Pipeline

**Happy Coding! 🚀**
