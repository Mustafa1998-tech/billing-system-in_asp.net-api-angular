# 🔐 Environment Variables Configuration

This document explains how to configure environment variables using the `.env` file for the Billing System.

---

## 📁 Files Overview

- **`.env`** - Contains your actual secrets and environment-specific values (DO NOT commit to version control)
- **`.env.example`** - Template showing all available environment variables (SAFE to commit)
- **`.gitignore`** - Ensures `.env` files are not committed to version control

---

## 🚀 Setup Instructions

### 1. Copy the Environment Template
```bash
cp .env.example .env
```

### 2. Configure Your Environment Variables
Edit the `.env` file with your specific values:

```bash
# Database Configuration
DB_SERVER=DESKTOP-OKFV1DJ
DB_NAME=BillingSystem
DB_ENGINE=SQL Server
DB_AUTHENTICATION=Windows Authentication

# JWT Configuration
JWT_KEY=YourSuperSecretKeyThatIsAtLeast32CharactersLong!
JWT_ISSUER=BillingSystem
JWT_AUDIENCE=BillingSystemUsers

# CORS Configuration
ALLOWED_ORIGINS=http://localhost:4200

# Payment Configuration
STRIPE_SECRET_KEY=sk_test_your_stripe_secret_key_here
STRIPE_PUBLISHABLE_KEY=pk_test_your_stripe_publishable_key_here
```

---

## 🔧 Environment Variables Reference

### Database Configuration
| Variable | Description | Default Value | Example |
|----------|-------------|--------------|---------|
| `DB_SERVER` | SQL Server instance name | `localhost` | `DESKTOP-OKFV1DJ` |
| `DB_NAME` | Database name | `BillingSystem` | `BillingSystem` |
| `DB_ENGINE` | Database engine type | `SQL Server` | `SQL Server` |
| `DB_AUTHENTICATION` | Authentication method | `Windows Authentication` | `Windows Authentication` |

### JWT Configuration
| Variable | Description | Default Value | Example |
|----------|-------------|--------------|---------|
| `JWT_KEY` | Secret key for JWT tokens | `YourSuperSecretKey...` | `mySuperSecretKey123!` |
| `JWT_ISSUER` | JWT token issuer | `BillingSystem` | `BillingSystem` |
| `JWT_AUDIENCE` | JWT token audience | `BillingSystemUsers` | `BillingSystemUsers` |

### CORS Configuration
| Variable | Description | Default Value | Example |
|----------|-------------|--------------|---------|
| `ALLOWED_ORIGINS` | Allowed frontend origins | `http://localhost:4200` | `http://localhost:4200,https://app.example.com` |

### Payment Configuration
| Variable | Description | Default Value | Example |
|----------|-------------|--------------|---------|
| `STRIPE_SECRET_KEY` | Stripe secret key | (none) | `sk_test_1234567890` |
| `STRIPE_PUBLISHABLE_KEY` | Stripe publishable key | (none) | `pk_test_1234567890` |

### Email Configuration (Future Use)
| Variable | Description | Default Value | Example |
|----------|-------------|--------------|---------|
| `SMTP_HOST` | SMTP server host | (none) | `smtp.gmail.com` |
| `SMTP_PORT` | SMTP server port | (none) | `587` |
| `SMTP_USERNAME` | SMTP username | (none) | `your-email@gmail.com` |
| `SMTP_PASSWORD` | SMTP password | (none) | `your-app-password` |

### Application Configuration
| Variable | Description | Default Value | Example |
|----------|-------------|--------------|---------|
| `ASPNETCORE_ENVIRONMENT` | .NET environment | `Development` | `Production` |
| `ASPNETCORE_URLS` | Application URLs | `http://localhost:5000` | `http://localhost:5000` |

---

## 🛡️ Security Best Practices

### 1. Never Commit `.env` Files
The `.env` file is included in `.gitignore` to prevent secrets from being committed to version control.

### 2. Use Different Values for Different Environments
- **Development**: Use test keys and local database
- **Production**: Use production keys and secure database
- **Staging**: Use staging-specific values

### 3. Rotate Secrets Regularly
- JWT keys should be rotated periodically
- API keys should be updated if compromised
- Database credentials should be changed regularly

### 4. Use Strong Secrets
```bash
# Good JWT Key (at least 32 characters)
JWT_KEY=MySuperSecretKeyForJWT2024!@#$%^&*()

# Bad JWT Key (too short)
JWT_KEY=secret
```

---

## 🌍 Environment-Specific Examples

### Development Environment (.env.development)
```bash
DB_SERVER=localhost
DB_NAME=BillingSystem_Dev
JWT_KEY=DevSecretKey123456789012345678901234
ALLOWED_ORIGINS=http://localhost:4200,http://localhost:3000
STRIPE_SECRET_KEY=sk_test_development_key
```

### Production Environment (.env.production)
```bash
DB_SERVER=prod-sql-server.company.com
DB_NAME=BillingSystem_Prod
JWT_KEY=ProdSuperSecretKey123456789012345678901234
ALLOWED_ORIGINS=https://app.company.com,https://admin.company.com
STRIPE_SECRET_KEY=sk_live_production_key
```

---

## 🔍 How It Works in Code

### Loading Environment Variables
```csharp
// Program.cs
Env.Load(); // Loads .env file

// Using environment variables
var dbServer = Environment.GetEnvironmentVariable("DB_SERVER") ?? "localhost";
var jwtKey = Environment.GetEnvironmentVariable("JWT_KEY") ?? "default-key";
```

### Connection String Building
```csharp
var connectionString = $"Server={Environment.GetEnvironmentVariable("DB_SERVER")};" +
                      $"Database={Environment.GetEnvironmentVariable("DB_NAME")};" +
                      $"Authentication={Environment.GetEnvironmentVariable("DB_AUTHENTICATION")};" +
                      "TrustServerCertificate=true;";
```

---

## 🚨 Troubleshooting

### Common Issues

1. **Environment Variables Not Loading**
   - Ensure `.env` file exists in the project root
   - Check that `DotNetEnv` package is installed
   - Verify `Env.Load()` is called before configuration

2. **Database Connection Issues**
   - Verify SQL Server is running
   - Check server name in `DB_SERVER`
   - Ensure Windows Authentication is properly configured

3. **JWT Token Issues**
   - Ensure `JWT_KEY` is at least 32 characters
   - Check that `JWT_ISSUER` and `JWT_AUDIENCE` match frontend configuration

4. **CORS Issues**
   - Verify frontend URL is in `ALLOWED_ORIGINS`
   - Check for trailing slashes in URLs

### Debugging Environment Variables
```csharp
// Debug: Print all environment variables
foreach (var env in Environment.GetEnvironmentVariables().Cast<System.Collections.DictionaryEntry>())
{
    Console.WriteLine($"{env.Key} = {env.Value}");
}
```

---

## 📋 Checklist Before Deployment

- [ ] `.env` file exists and is configured
- [ ] All required environment variables are set
- [ ] Secrets are strong and secure
- [ ] Database connection works
- [ ] JWT configuration is correct
- [ ] CORS origins are properly set
- [ ] Payment provider keys are valid
- [ ] `.env` is in `.gitignore`
- [ ] No sensitive data in committed files

---

## 🔄 Advanced Configuration

### Multiple Environment Files
You can use different `.env` files for different environments:

```bash
# Development
cp .env.example .env.development

# Production
cp .env.example .env.production

# Load specific environment file
Env.Load(".env.production");
```

### Environment Variable Precedence
1. System environment variables
2. `.env` file variables
3. Default values in code

---

**Last Updated**: January 29, 2026  
**Version**: 1.0  
**Framework**: .NET 10 Web API
