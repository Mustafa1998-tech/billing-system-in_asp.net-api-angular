describe('Authentication', () => {
  beforeEach(() => {
    // Clear localStorage before each test
    cy.clearLocalStorage();
    cy.visit('/login');
  });

  it('should display login form', () => {
    cy.get('h2').should('contain', 'Login');
    cy.get('input[formcontrolname="email"]').should('be.visible');
    cy.get('input[formcontrolname="password"]').should('be.visible');
    cy.get('button[type="submit"]').should('be.visible');
  });

  it('should show validation errors for empty fields', () => {
    cy.get('button[type="submit"]').click();
    
    cy.get('input[formcontrolname="email"]')
      .should('have.class', 'ng-invalid')
      .and('have.attr', 'required');
    
    cy.get('input[formcontrolname="password"]')
      .should('have.class', 'ng-invalid')
      .and('have.attr', 'required');
  });

  it('should show validation error for invalid email', () => {
    cy.get('input[formcontrolname="email"]').type('invalid-email');
    cy.get('input[formcontrolname="password"]').type('password123');
    cy.get('button[type="submit"]').click();
    
    cy.get('input[formcontrolname="email"]').should('have.class', 'ng-invalid');
  });

  it('should show validation error for short password', () => {
    cy.get('input[formcontrolname="email"]').type('admin@example.com');
    cy.get('input[formcontrolname="password"]').type('123');
    cy.get('button[type="submit"]').click();
    
    cy.get('input[formcontrolname="password"]').should('have.class', 'ng-invalid');
  });

  it('should login successfully with valid credentials', () => {
    // Mock the login API response
    cy.intercept('POST', '**/api/auth/login', {
      statusCode: 200,
      body: {
        token: 'mock-jwt-token',
        user: {
          id: 1,
          email: 'admin@example.com',
          name: 'Admin User',
          role: 'Admin'
        }
      }
    }).as('loginRequest');

    cy.get('input[formcontrolname="email"]').type('admin@example.com');
    cy.get('input[formcontrolname="password"]').type('admin123');
    cy.get('button[type="submit"]').click();

    // Wait for the API call
    cy.wait('@loginRequest');

    // Should redirect to dashboard
    cy.url().should('include', '/admin/dashboard');
    
    // Should store token in localStorage
    cy.window().then((win) => {
      expect(win.localStorage.getItem('token')).to.equal('mock-jwt-token');
    });
  });

  it('should show error message for invalid credentials', () => {
    // Mock failed login response
    cy.intercept('POST', '**/api/auth/login', {
      statusCode: 401,
      body: { message: 'Invalid email or password' }
    }).as('loginFailed');

    cy.get('input[formcontrolname="email"]').type('invalid@example.com');
    cy.get('input[formcontrolname="password"]').type('wrongpassword');
    cy.get('button[type="submit"]').click();

    cy.wait('@loginFailed');

    // Should show error message
    cy.get('.alert-danger, .error-message').should('be.visible');
    cy.get('.alert-danger, .error-message').should('contain', 'Invalid email or password');
    
    // Should not redirect
    cy.url().should('include', '/login');
  });

  it('should show loading state during login', () => {
    // Mock delayed response
    cy.intercept('POST', '**/api/auth/login', {
      statusCode: 200,
      body: {
        token: 'mock-jwt-token',
        user: {
          id: 1,
          email: 'admin@example.com',
          name: 'Admin User',
          role: 'Admin'
        }
      },
      delay: 1000
    }).as('loginRequest');

    cy.get('input[formcontrolname="email"]').type('admin@example.com');
    cy.get('input[formcontrolname="password"]').type('admin123');
    cy.get('button[type="submit"]').click();

    // Should show loading state
    cy.get('button[type="submit"]').should('be.disabled');
    cy.get('button[type="submit"]').should('contain', 'Loading');
  });

  it('should redirect customer user to customer invoices', () => {
    // Mock login response for customer
    cy.intercept('POST', '**/api/auth/login', {
      statusCode: 200,
      body: {
        token: 'mock-customer-token',
        user: {
          id: 2,
          email: 'customer@example.com',
          name: 'Customer User',
          role: 'Customer'
        }
      }
    }).as('customerLogin');

    cy.get('input[formcontrolname="email"]').type('customer@example.com');
    cy.get('input[formcontrolname="password"]').type('password123');
    cy.get('button[type="submit"]').click();

    cy.wait('@customerLogin');

    // Should redirect to customer invoices
    cy.url().should('include', '/customer/invoices');
  });
});
