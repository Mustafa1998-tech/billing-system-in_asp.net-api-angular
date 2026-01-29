# 🧪 Testing Guide - Billing System

## 📚 Overview

This guide provides comprehensive instructions for running and maintaining tests for the Billing System. It covers unit tests, integration tests, end-to-end tests, and continuous integration.

---

## 🚀 Quick Start

### Prerequisites
- **.NET 10 SDK** for backend testing
- **Node.js 18+** and **npm** for frontend testing
- **Git** for version control

### Initial Setup
```bash
# Clone the repository
git clone <repository-url>
cd BillingSystems

# Backend setup
cd BillingSystem.API
dotnet restore

# Frontend setup
cd ../billing-system-ui
npm install
```

---

## 🔧 Backend Testing

### Running Unit Tests
```bash
cd BillingSystem.API

# Run all tests
dotnet test

# Run tests with coverage
dotnet test --collect:"XPlat Code Coverage"

# Run specific test file
dotnet test Tests/AuthServiceTests.cs

# Run tests with detailed output
dotnet test --verbosity normal
```

### Test Structure
```
BillingSystem.API/Tests/
├── AuthControllerTests.cs          # Controller tests
├── AuthServiceTests.cs             # Service tests
├── InvoiceServiceTests.cs          # Business logic tests
├── IntegrationTests/
│   └── ApiIntegrationTests.cs      # API endpoint tests
└── Factories/
    ├── TestDataFactory.cs          # Test data generation
    └── DatabaseFixture.cs          # Database setup
```

### Writing New Tests
```csharp
[Fact]
public async Task ServiceMethod_WithValidInput_ReturnsExpectedResult()
{
    // Arrange
    var testData = TestDataFactory.CreateTestInvoice();
    
    // Act
    var result = await _service.ServiceMethod(testData);
    
    // Assert
    result.Should().NotBeNull();
    result.Status.Should().Be(InvoiceStatus.Draft);
}
```

---

## 🌐 Frontend Testing

### Running Unit Tests
```bash
cd billing-system-ui

# Run all unit tests
npm run test

# Run tests in watch mode
npm run test -- --watch

# Run tests with coverage
npm run test -- --code-coverage

# Run tests in Chrome (headless)
npm run test -- --browsers=ChromeHeadless
```

### Running E2E Tests
```bash
cd billing-system-ui

# Install Cypress (first time only)
npx cypress install

# Open Cypress test runner
npx cypress open

# Run all E2E tests from CLI
npm run test:e2e

# Run specific test file
npx cypress run --spec "cypress/e2e/auth.cy.ts"
```

### Test Structure
```
billing-system-ui/
├── src/
│   ├── app/
│   │   ├── core/services/
│   │   │   ├── auth.service.ts
│   │   │   └── auth.service.spec.ts      # Unit tests
│   │   └── features/
│   │       └── auth/
│   │           ├── login.component.ts
│   │           └── login.component.spec.ts # Component tests
├── cypress/
│   ├── e2e/
│   │   ├── auth.cy.ts                    # E2E auth tests
│   │   └── invoices.cy.ts                # E2E invoice tests
│   ├── support/
│   │   ├── commands.ts                   # Custom commands
│   │   └── e2e.ts                        # Test setup
│   └── cypress.config.ts                 # Cypress configuration
├── karma.conf.js                         # Karma configuration
└── src/test.ts                           # Test entry point
```

### Writing New Component Tests
```typescript
describe('ComponentName', () => {
  let component: ComponentName;
  let fixture: ComponentFixture<ComponentName>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ComponentName],
      imports: [ReactiveFormsModule, HttpClientTestingModule]
    }).compileComponents();

    fixture = TestBed.createComponent(ComponentName);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
```

### Writing New E2E Tests
```typescript
describe('Feature Name', () => {
  beforeEach(() => {
    cy.login('admin@example.com', 'admin123');
    cy.visit('/admin/invoices');
  });

  it('should perform action', () => {
    cy.get('[data-cy=action-button]').click();
    cy.get('[data-cy=result]').should('be.visible');
  });
});
```

---

## 📊 Test Coverage

### Backend Coverage
```bash
cd BillingSystem.API

# Generate coverage report
dotnet test --collect:"XPlat Code Coverage"

# View coverage in browser
# Open TestResults/*/index.html in browser
```

### Frontend Coverage
```bash
cd billing-system-ui

# Generate coverage report
npm run test -- --code-coverage

# View coverage report
# Open coverage/billing-system-ui/index.html in browser
```

### Coverage Targets
- **Backend**: > 80% line coverage
- **Frontend**: > 75% line coverage
- **E2E**: > 60% feature coverage

---

## 🔍 Debugging Tests

### Backend Debugging
```bash
# Run tests with debugger
dotnet test --logger "console;verbosity=detailed"

# Run specific test with debugger
dotnet test --filter "TestMethodName" --logger "console;verbosity=detailed"
```

### Frontend Debugging
```bash
# Debug unit tests
npm run test -- --watch --browsers=Chrome

# Debug E2E tests
npx cypress open
# Click on test file to run in test runner with dev tools
```

### Common Issues
1. **Test isolation**: Ensure tests don't depend on each other
2. **Mock setup**: Verify mocks are properly configured
3. **Async handling**: Use proper async/await patterns
4. **Database cleanup**: Clean up test data after each test

---

## 🏗️ Continuous Integration

### GitHub Actions
The CI/CD pipeline automatically runs:
- Backend unit and integration tests
- Frontend unit tests
- E2E tests
- Security scans
- Code quality checks

### Local CI Testing
```bash
# Run all tests locally (simulate CI)
cd BillingSystem.API && dotnet test
cd ../billing-system-ui && npm run test
cd ../billing-system-ui && npm run test:e2e
```

### Quality Gates
- All tests must pass
- Coverage thresholds must be met
- No security vulnerabilities
- Code quality standards maintained

---

## 📝 Best Practices

### Test Organization
- **Arrange, Act, Assert** pattern
- Descriptive test names
- One assertion per test when possible
- Use test factories for consistent data

### Mocking Strategy
- Mock external dependencies
- Use dependency injection
- Verify mock interactions
- Keep mocks simple and focused

### Test Data Management
- Use factory pattern for test data
- Clean up data after each test
- Use deterministic data
- Avoid hardcoded values

### Performance Considerations
- Use in-memory databases for tests
- Parallelize test execution
- Cache expensive setup operations
- Optimize test data generation

---

## 🔧 Configuration

### Backend Test Configuration
```csharp
// Tests/IntegrationTests/ApiIntegrationTests.cs
public class ApiIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    
    public ApiIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                // Configure test services
            });
        });
    }
}
```

### Frontend Test Configuration
```typescript
// karma.conf.js
module.exports = function (config) {
  config.set({
    frameworks: ['jasmine', '@angular-devkit/build-angular'],
    plugins: [
      require('karma-jasmine'),
      require('karma-chrome-launcher'),
      require('karma-coverage')
    ],
    coverageReporter: {
      dir: 'coverage/',
      reporters: [
        { type: 'html' },
        { type: 'text-summary' }
      ]
    }
  });
};
```

---

## 📋 Test Checklist

### Before Committing
- [ ] All unit tests pass
- [ ] Integration tests pass
- [ ] E2E tests pass
- [ ] Coverage thresholds met
- [ ] No test flakiness
- [ ] Tests are isolated

### Before Release
- [ ] Full regression testing
- [ ] Cross-browser testing
- [ ] Performance testing
- [ ] Security testing
- [ ] Accessibility testing
- [ ] User acceptance testing

---

## 🆘 Troubleshooting

### Common Test Failures
1. **Database Connection Issues**
   - Check connection strings
   - Verify test database setup
   - Ensure proper cleanup

2. **Authentication Failures**
   - Verify JWT token generation
   - Check mock authentication setup
   - Ensure proper headers

3. **Timeout Issues**
   - Increase timeout values
   - Check for async operations
   - Verify network connectivity

### Getting Help
- Check test logs for detailed error messages
- Review CI/CD pipeline logs
- Consult team documentation
- Reach out to QA team

---

## 📚 Additional Resources

### Documentation
- [xUnit Documentation](https://xunit.net/)
- [Jasmine Documentation](https://jasmine.github.io/)
- [Cypress Documentation](https://docs.cypress.io/)
- [Angular Testing Guide](https://angular.io/guide/testing)

### Tools
- **Visual Studio Code**: Test explorer extensions
- **JetBrains Rider**: Integrated test runner
- **Chrome DevTools**: Frontend debugging
- **Postman**: API testing

---

*This guide is maintained by the QA team. Please report any issues or suggestions for improvement.*
