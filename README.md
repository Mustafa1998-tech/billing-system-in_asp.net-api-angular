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

---

## 🏗️ Architecture & Design Patterns

### Design Patterns Implemented
1. **Repository Pattern** - Clean data access abstraction
2. **Unit of Work Pattern** - Transaction management
3. **Factory Pattern** - Invoice and payment creation
4. **Observer Pattern** - Invoice status notifications
5. **State Pattern** - Invoice status transitions
6. **Strategy Pattern** - Payment processing methods

### Database Architecture
- **SQL Server** with Windows Authentication
- **Entity Framework Core 10** with migrations
- **Repository Pattern** for data access
- **LINQ Extensions** for advanced querying

---

## 🛠️ Tech Stack

### Frontend
- **Angular 17+** with latest features
- **TypeScript** for type safety
- **RxJS** for reactive programming
- **Angular Material** for UI components
- **Chart.js** for data visualization
- **Environment Configuration** for multi-environment support

### Backend
- **.NET 10 Web API** with latest features
- **Entity Framework Core 10** with SQL Server
- **SQL Server** with Windows Authentication
- **JWT Authentication** with secure tokens
- **BCrypt** for password hashing
- **Serilog** for structured logging
- **DotNetEnv** for environment variables
- **Stripe SDK** ready for payment integration

---

## 📁 Enhanced Project Structure

```
/BillingSystem.API/              # .NET Backend
  ├── Controllers/              # API Controllers
  ├── Services/                 # Business Logic Services
  ├── Repositories/             # Repository Pattern Implementation
  ├── Strategies/               # Payment Strategy Pattern
  ├── State/                    # State Pattern Implementation
  ├── Factories/                # Factory Pattern Implementation
  ├── Observers/                # Observer Pattern Implementation
  ├── Extensions/               # LINQ Extensions
  ├── Models/                   # Domain Models
  ├── DTOs/                     # Data Transfer Objects
  ├── Data/                     # Database Context
  ├── Migrations/               # Database Migrations
  ├── Tests/                    # Unit & Integration Tests
  ├── .env                      # Environment Variables (Secret)
  ├── .env.example              # Environment Template
  ├── Program.cs                # Application Entry Point
  └── appsettings.json          # Configuration File

/billing-system-ui/             # Angular Frontend
  ├── src/
  │   ├── app/
  │   │   ├── core/             # Services, Guards, Interceptors
  │   │   ├── shared/           # Shared Components
  │   │   ├── features/         # Feature Modules
  │   │   └── environments/     # Environment Configuration
  │   ├── styles.scss           # Global Styles
  │   └── index.html            # Entry HTML
  ├── .env.example              # Environment Template
  ├── package.json             # Dependencies
  └── angular.json             # Angular Configuration
```

---

## 🚀 Getting Started

### Prerequisites

- **Node.js** 18+ and npm
- **.NET 10 SDK**
- **Angular CLI**: `npm install -g @angular/cli`
- **SQL Server** with Windows Authentication
- **Git** for version control

---

### Backend Setup

1. **Navigate to backend directory:**
```bash
cd BillingSystem.API
```

2. **Configure Environment Variables:**
```bash
# Copy environment template
cp .env.example .env

# Edit .env with your configuration
DB_SERVER=DESKTOP-OKFV1DJ
DB_NAME=BillingSystem
DB_AUTHENTICATION=Windows Authentication
JWT_KEY=YourSuperSecretKeyThatIsAtLeast32CharactersLong!
```

3. **Restore packages:**
```bash
dotnet restore
```

4. **Apply database migrations:**
```bash
dotnet ef database update
```

5. **Run the application:**
```bash
dotnet run
```

**Backend will run on:** `http://localhost:5000`  
**Swagger UI:** `http://localhost:5000/swagger`

---

### Frontend Setup

1. **Navigate to frontend directory:**
```bash
cd billing-system-ui
```

2. **Configure Environment:**
```bash
# Copy environment template
cp .env.example .env

# Edit with your API URL
API_URL=http://localhost:5000/api
```

3. **Install dependencies:**
```bash
npm install
```

4. **Run the application:**
```bash
ng serve
```

**Frontend will run on:** `http://localhost:4200`

---

## 🔐 Default Login Credentials

```
Email: admin@example.com
Password: admin123
```

---

## 📊 Database Configuration

### SQL Server Setup
The application uses **SQL Server** with Windows Authentication:

```bash
# Connection String Format:
Server=DESKTOP-OKFV1DJ;Database=BillingSystem;Database Engine=SQL Server;Authentication=Windows Authentication;TrustServerCertificate=true;
```

### Database Migrations
- Initial migration created automatically
- Seed data includes admin user and sample invoices
- Migration files in `/Migrations/` folder

---

## 🎨 Pages Overview

### Admin Pages
1. **Login** - `/login` - Secure authentication
2. **Dashboard** - `/admin/dashboard` - Real-time analytics
3. **Invoices List** - `/admin/invoices` - Advanced filtering & search
4. **Create Invoice** - `/admin/invoices/create` - Factory pattern creation
5. **Invoice Details** - `/admin/invoices/:id` - Complete invoice management

### Customer Pages
6. **Invoice View** - `/invoice/:token` - Public secure invoice viewing
7. **Payment Processing** - `/payment/:token` - Strategy pattern payment
8. **Payment Success** - `/payment/success` - Confirmation page
9. **Payment Failed** - `/payment/failed` - Error handling

---

## 🔌 Enhanced API Endpoints

### Authentication
- `POST /api/auth/login` - JWT authentication

### Invoices (Enhanced)
- `GET /api/invoices` - Get all invoices with pagination
- `GET /api/invoices/filtered` - Advanced filtering with LINQ extensions
- `GET /api/invoices/{id}` - Get invoice by ID
- `GET /api/invoices/token/{token}` - Get invoice by token (public)
- `POST /api/invoices` - Create invoice (Factory pattern)
- `POST /api/invoices/{id}/issue` - Issue invoice (State pattern)
- `POST /api/invoices/{id}/cancel` - Cancel invoice (State pattern)
- `GET /api/invoices/stats` - Get statistics
- `GET /api/invoices/revenue-chart` - Get revenue analytics
- `GET /api/invoices/metrics` - Get comprehensive metrics
- `GET /api/invoices/overdue` - Get overdue invoices
- `GET /api/invoices/due-within/{days}` - Get invoices due within days

### Payments (Strategy Pattern)
- `POST /api/payments/create-intent` - Create payment intent
- `POST /api/payments/process` - Process payment with strategy
- `GET /api/payments/methods` - Get available payment methods
- `GET /api/payments/strategies` - Get payment strategy information
- `GET /api/payments/invoice/{id}` - Get payments by invoice
- `POST /api/payments/refund` - Refund payment
- `POST /api/payments/mock-success` - Mock payment for testing

---

## 🎯 How It Works

### Invoice Flow (State Pattern)
1. **Admin creates invoice** → Status: `Draft`
2. **Admin issues invoice** → Status: `Issued` (Observer pattern notification)
3. **Customer opens invoice link** → Public page
4. **Customer selects payment method** → Strategy pattern selection
5. **Payment processed** → Status: `Paid` or `Failed`
6. **Notifications sent** → Observer pattern email + audit logging

### Payment Processing (Strategy Pattern)
- **Mock Strategy** - For testing and development
- **Stripe Strategy** - Ready for production integration
- **Extensible** - Easy addition of new payment providers

### Data Access (Repository Pattern)
- **Generic Repository** - Base CRUD operations
- **Specific Repositories** - Invoice and Payment repositories
- **Unit of Work** - Transaction management
- **LINQ Extensions** - Advanced querying capabilities

---

## 💳 Payment Gateway Integration

### Currently Supported
- ✅ **Mock Payment** - For testing and development
- ✅ **Strategy Pattern** - Easy provider switching
- ✅ **Payment Intent Creation** - Secure payment processing

### Stripe Integration (Ready)
1. **Configure Stripe Keys:**
```bash
STRIPE_SECRET_KEY=sk_test_your_key
STRIPE_PUBLISHABLE_KEY=pk_test_your_key
```

2. **Frontend Integration:**
```typescript
// Payment processing with Stripe
this.paymentService.processPayment(invoiceToken, 'Stripe', amount);
```

3. **Backend Strategy:**
```csharp
// Stripe payment strategy implementation
public class StripePaymentStrategy : IPaymentStrategy
```

---

## 🔒 Enhanced Security Features

- ✅ **JWT Token Authentication** with secure validation
- ✅ **Password Hashing** with BCrypt
- ✅ **Environment Variables** for secrets management
- ✅ **CORS Configuration** for frontend integration
- ✅ **Secure Invoice Tokens** (UUID-based)
- ✅ **Protected API Endpoints** with authorization
- ✅ **Input Validation** and sanitization
- ✅ **Audit Logging** for all operations
- ✅ **SQL Injection Protection** with Entity Framework
- ✅ **Windows Authentication** for database access

---

## 📈 Advanced Features

### Analytics & Metrics
- **Real-time Dashboard** with KPIs
- **Revenue Analytics** with date filtering
- **Payment Metrics** with success rates
- **Customer Analytics** with payment patterns
- **Overdue Invoice Tracking** with aging reports

### Advanced Filtering
- **Multi-field Search** across invoices
- **Date Range Filtering** for reports
- **Amount Range Filtering** for financial analysis
- **Status-based Filtering** for workflow management
- **Customer-based Filtering** for client management

### Notification System
- **Email Notifications** (Observer pattern)
- **Audit Logging** for compliance
- **Real-time Updates** for dashboard
- **Payment Status Notifications** for customers

---

## 🔧 Configuration

### Environment Variables
```bash
# Database Configuration
DB_SERVER=DESKTOP-OKFV1DJ
DB_NAME=BillingSystem
DB_AUTHENTICATION=Windows Authentication

# JWT Configuration
JWT_KEY=YourSuperSecretKeyThatIsAtLeast32CharactersLong!
JWT_ISSUER=BillingSystem
JWT_AUDIENCE=BillingSystemUsers

# Payment Configuration
STRIPE_SECRET_KEY=sk_test_your_stripe_secret_key_here
STRIPE_PUBLISHABLE_KEY=pk_test_your_stripe_publishable_key_here

# CORS Configuration
ALLOWED_ORIGINS=http://localhost:4200
```

### Frontend Environment
```typescript
// Development (environment.ts)
export const environment = {
  production: false,
  apiUrl: 'http://localhost:5000/api',
  stripePublishableKey: 'pk_test_your_stripe_publishable_key_here'
};

// Production (environment.prod.ts)
export const environment = {
  production: true,
  apiUrl: 'https://your-api-domain.com/api',
  stripePublishableKey: 'pk_live_your_stripe_publishable_key_here'
};
```

---

## 🧪 Testing

### Unit Tests
- **Repository Pattern** testing with mocking
- **Service Layer** testing with dependency injection
- **State Pattern** testing with state transitions
- **Strategy Pattern** testing with payment methods

### Integration Tests
- **API Endpoint** testing with TestServer
- **Database Integration** testing with in-memory database
- **Authentication Flow** testing with JWT tokens
- **Payment Processing** testing with mock providers

### Manual Testing
1. **Login** with admin credentials
2. **Create Invoice** using factory pattern
3. **Issue Invoice** to trigger state change
4. **Process Payment** using strategy pattern
5. **Verify Notifications** from observer pattern
6. **Check Analytics** with real-time metrics

---

## 🐛 Troubleshooting

### Backend Issues

**Database Connection:**
```bash
# Check SQL Server is running
# Verify Windows Authentication
# Check connection string in .env
```

**Migration Issues:**
```bash
# Recreate database
dotnet ef database drop
dotnet ef database update
```

**Port Conflicts:**
```bash
# Change port
dotnet run --urls "http://localhost:5001"
```

### Frontend Issues

**CORS Errors:**
- Ensure backend is running
- Check CORS policy in `Program.cs`
- Verify API URL in environment files

**Environment Variables:**
- Check `.env` file exists
- Verify variable names match
- Restart application after changes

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

### Technical Improvements
- [ ] **CQRS Pattern** for command/query separation
- [ ] **Event Sourcing** for audit trails
- [ ] **Redis Caching** for performance
- [ ] **Docker Containers** for deployment
- [ ] **Kubernetes** for orchestration
- [ ] **Microservices** architecture
- [ ] **GraphQL API** for flexible queries

---

## 📚 Documentation

- **[Design Patterns Summary](DESIGN_PATTERNS_SUMMARY.md)** - Complete pattern documentation
- **[Environment Configuration](ENVIRONMENT_CONFIGURATION.md)** - Environment setup guide
- **[Frontend Update Summary](FRONTEND_UPDATE_SUMMARY.md)** - Frontend enhancements
- **[API Documentation](http://localhost:5000/swagger)** - Interactive API docs

---

## 📄 License

This project is for educational purposes and demonstration of enterprise architecture patterns.

---

## 👨‍💻 Author

Built as a comprehensive learning project showcasing enterprise-grade .NET and Angular development with design patterns.

---

## 🙏 Acknowledgments

- **Microsoft .NET Team** for excellent framework
- **Angular Team** for powerful frontend framework
- **SQL Server Team** for robust database
- **Stripe** for payment processing inspiration
- **Design Patterns Community** for architectural guidance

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
```

**Happy Coding! 🚀**

---

**Version**: 2.0  
**Last Updated**: January 29, 2026  
**Architecture**: Enterprise Design Patterns  
**Database**: SQL Server  
**Framework**: .NET 10 & Angular 17
