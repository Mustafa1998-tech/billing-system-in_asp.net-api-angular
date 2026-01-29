// Custom Cypress commands for the billing system

declare global {
  namespace Cypress {
    interface Chainable {
      /**
       * Login with email and password
       * @param email - User email
       * @param password - User password
       */
      login(email: string, password: string): Chainable<void>;

      /**
       * Create a mock invoice via API
       * @param invoiceData - Invoice data
       */
      createInvoice(invoiceData: any): Chainable<any>;

      /**
       * Setup authenticated state
       * @param user - User data (optional)
       */
      setupAuth(user?: any): Chainable<void>;

      /**
       * Check if element is visible and contains text
       * @param text - Text to check for
       */
      shouldBeVisibleAndContain(text: string): Chainable<void>;
    }
  }
}

Cypress.Commands.add('login', (email: string, password: string) => {
  cy.intercept('POST', '**/api/auth/login', {
    statusCode: 200,
    body: {
      token: 'mock-jwt-token',
      user: {
        id: 1,
        email: email,
        name: email.includes('admin') ? 'Admin User' : 'Customer User',
        role: email.includes('admin') ? 'Admin' : 'Customer'
      }
    }
  }).as('loginRequest');

  cy.visit('/login');
  cy.get('input[formcontrolname="email"]').type(email);
  cy.get('input[formcontrolname="password"]').type(password);
  cy.get('button[type="submit"]').click();
  cy.wait('@loginRequest');

  // Store token in localStorage
  cy.window().then((win) => {
    win.localStorage.setItem('token', 'mock-jwt-token');
  });
});

Cypress.Commands.add('createInvoice', (invoiceData: any) => {
  return cy.request({
    method: 'POST',
    url: `${Cypress.env('apiUrl')}/invoices`,
    headers: {
      'Authorization': `Bearer mock-jwt-token`
    },
    body: invoiceData
  });
});

Cypress.Commands.add('setupAuth', (user?: any) => {
  const defaultUser = user || {
    id: 1,
    email: 'admin@example.com',
    name: 'Admin User',
    role: 'Admin'
  };

  cy.window().then((win) => {
    win.localStorage.setItem('token', 'mock-jwt-token');
    win.localStorage.setItem('user', JSON.stringify(defaultUser));
  });
});

Cypress.Commands.add('shouldBeVisibleAndContain', (text: string) => {
  cy.should('be.visible').and('contain', text);
});

// Export for TypeScript
export {};
