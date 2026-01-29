describe('Invoice Management', () => {
  beforeEach(() => {
    // Login before each test
    cy.login('admin@example.com', 'admin123');
    cy.visit('/admin/invoices');
  });

  it('should display invoices list page', () => {
    cy.url().should('include', '/admin/invoices');
    cy.get('h1, h2').should('contain', 'Invoices');
  });

  it('should load and display invoices', () => {
    // Mock API response for invoices
    cy.intercept('GET', '**/api/invoices', {
      statusCode: 200,
      body: [
        {
          id: 1,
          invoiceNumber: '#123',
          customerName: 'John Doe',
          customerEmail: 'john@example.com',
          amount: 100.00,
          status: 'Draft',
          dueDate: '2024-12-31T23:59:59Z',
          createdAt: '2024-01-01T10:00:00Z',
          token: 'abc-123-token'
        },
        {
          id: 2,
          invoiceNumber: '#124',
          customerName: 'Jane Smith',
          customerEmail: 'jane@example.com',
          amount: 250.50,
          status: 'Issued',
          dueDate: '2024-12-25T23:59:59Z',
          createdAt: '2024-01-02T10:00:00Z',
          token: 'def-456-token'
        }
      ]
    }).as('getInvoices');

    cy.wait('@getInvoices');

    // Should display invoice data
    cy.get('[data-cy=invoice-row]').should('have.length', 2);
    cy.get('[data-cy=invoice-row]').first().should('contain', '#123');
    cy.get('[data-cy=invoice-row]').first().should('contain', 'John Doe');
    cy.get('[data-cy=invoice-row]').first().should('contain', '$100.00');
    cy.get('[data-cy=invoice-row]').first().should('contain', 'Draft');
  });

  it('should navigate to create invoice page', () => {
    cy.get('[data-cy=create-invoice-btn]').click();
    cy.url().should('include', '/admin/invoices/create');
  });

  it('should create a new invoice', () => {
    cy.visit('/admin/invoices/create');

    // Mock create invoice API
    cy.intercept('POST', '**/api/invoices', {
      statusCode: 201,
      body: {
        id: 3,
        invoiceNumber: '#125',
        customerName: 'Test Customer',
        customerEmail: 'test@example.com',
        amount: 150.00,
        status: 'Draft',
        dueDate: '2024-12-30T23:59:59Z',
        createdAt: '2024-01-03T10:00:00Z',
        token: 'ghi-789-token'
      }
    }).as('createInvoice');

    // Fill out the form
    cy.get('[formcontrolname="customerName"]').type('Test Customer');
    cy.get('[formcontrolname="customerEmail"]').type('test@example.com');
    cy.get('[formcontrolname="amount"]').type('150');
    cy.get('[formcontrolname="dueDate"]').type('2024-12-30');
    cy.get('[formcontrolname="notes"]').type('Test invoice notes');

    // Submit the form
    cy.get('[data-cy=save-invoice-btn]').click();

    cy.wait('@createInvoice');

    // Should redirect to invoice details
    cy.url().should('include', '/admin/invoices/3');
  });

  it('should validate required fields on create invoice', () => {
    cy.visit('/admin/invoices/create');

    // Try to submit empty form
    cy.get('[data-cy=save-invoice-btn]').click();

    // Should show validation errors
    cy.get('[formcontrolname="customerName"]').should('have.class', 'ng-invalid');
    cy.get('[formcontrolname="customerEmail"]').should('have.class', 'ng-invalid');
    cy.get('[formcontrolname="amount"]').should('have.class', 'ng-invalid');
    cy.get('[formcontrolname="dueDate"]').should('have.class', 'ng-invalid');
  });

  it('should issue an invoice', () => {
    // Mock invoice details API
    cy.intercept('GET', '**/api/invoices/1', {
      statusCode: 200,
      body: {
        id: 1,
        invoiceNumber: '#123',
        customerName: 'John Doe',
        customerEmail: 'john@example.com',
        amount: 100.00,
        status: 'Draft',
        dueDate: '2024-12-31T23:59:59Z',
        createdAt: '2024-01-01T10:00:00Z',
        token: 'abc-123-token'
      }
    }).as('getInvoice');

    // Mock issue invoice API
    cy.intercept('POST', '**/api/invoices/1/issue', {
      statusCode: 200,
      body: {
        id: 1,
        invoiceNumber: '#123',
        customerName: 'John Doe',
        customerEmail: 'john@example.com',
        amount: 100.00,
        status: 'Issued',
        dueDate: '2024-12-31T23:59:59Z',
        createdAt: '2024-01-01T10:00:00Z',
        token: 'abc-123-token'
      }
    }).as('issueInvoice');

    cy.visit('/admin/invoices/1');
    cy.wait('@getInvoice');

    // Click issue button
    cy.get('[data-cy=issue-invoice-btn]').click();
    cy.wait('@issueInvoice');

    // Should show updated status
    cy.get('[data-cy=invoice-status]').should('contain', 'Issued');
  });

  it('should cancel an invoice', () => {
    // Mock invoice details API
    cy.intercept('GET', '**/api/invoices/1', {
      statusCode: 200,
      body: {
        id: 1,
        invoiceNumber: '#123',
        customerName: 'John Doe',
        customerEmail: 'john@example.com',
        amount: 100.00,
        status: 'Issued',
        dueDate: '2024-12-31T23:59:59Z',
        createdAt: '2024-01-01T10:00:00Z',
        token: 'abc-123-token'
      }
    }).as('getInvoice');

    // Mock cancel invoice API
    cy.intercept('POST', '**/api/invoices/1/cancel', {
      statusCode: 200,
      body: {
        id: 1,
        invoiceNumber: '#123',
        customerName: 'John Doe',
        customerEmail: 'john@example.com',
        amount: 100.00,
        status: 'Cancelled',
        dueDate: '2024-12-31T23:59:59Z',
        createdAt: '2024-01-01T10:00:00Z',
        token: 'abc-123-token'
      }
    }).as('cancelInvoice');

    cy.visit('/admin/invoices/1');
    cy.wait('@getInvoice');

    // Click cancel button
    cy.get('[data-cy=cancel-invoice-btn]').click();
    cy.wait('@cancelInvoice');

    // Should show updated status
    cy.get('[data-cy=invoice-status]').should('contain', 'Cancelled');
  });

  it('should filter invoices by status', () => {
    // Mock filtered invoices API
    cy.intercept('GET', '**/api/invoices*', {
      statusCode: 200,
      body: [
        {
          id: 2,
          invoiceNumber: '#124',
          customerName: 'Jane Smith',
          customerEmail: 'jane@example.com',
          amount: 250.50,
          status: 'Issued',
          dueDate: '2024-12-25T23:59:59Z',
          createdAt: '2024-01-02T10:00:00Z',
          token: 'def-456-token'
        }
      ]
    }).as('getFilteredInvoices');

    // Select status filter
    cy.get('[data-cy=status-filter]').select('Issued');
    cy.wait('@getFilteredInvoices');

    // Should show only issued invoices
    cy.get('[data-cy=invoice-row]').should('have.length', 1);
    cy.get('[data-cy=invoice-row]').should('contain', 'Issued');
  });

  it('should search invoices by customer name', () => {
    // Mock search results
    cy.intercept('GET', '**/api/invoices*', {
      statusCode: 200,
      body: [
        {
          id: 1,
          invoiceNumber: '#123',
          customerName: 'John Doe',
          customerEmail: 'john@example.com',
          amount: 100.00,
          status: 'Draft',
          dueDate: '2024-12-31T23:59:59Z',
          createdAt: '2024-01-01T10:00:00Z',
          token: 'abc-123-token'
        }
      ]
    }).as('searchInvoices');

    // Search for customer
    cy.get('[data-cy=search-input]').type('John Doe');
    cy.wait('@searchInvoices');

    // Should show matching results
    cy.get('[data-cy=invoice-row]').should('have.length', 1);
    cy.get('[data-cy=invoice-row]').should('contain', 'John Doe');
  });
});
