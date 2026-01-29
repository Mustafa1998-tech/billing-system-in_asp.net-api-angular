import { Component, Input } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  selector: 'app-quick-nav',
  templateUrl: './quick-nav.component.html',
  styleUrls: ['./quick-nav.component.scss']
})
export class QuickNavComponent {
  @Input() showAdminOnly: boolean = false;
  @Input() showCustomerOnly: boolean = false;

  constructor(private router: Router) {}

  // Admin navigation
  navigateToDashboard() {
    this.router.navigate(['/admin/dashboard']);
  }

  navigateToInvoices() {
    this.router.navigate(['/admin/invoices']);
  }

  navigateToCreateInvoice() {
    this.router.navigate(['/admin/invoices/create']);
  }

  navigateToInvoiceDetails(id: number) {
    this.router.navigate(['/admin/invoices', id]);
  }

  // Customer navigation
  navigateToCustomerInvoice(token: string) {
    this.router.navigate(['/invoice', token]);
  }

  navigateToPaymentSuccess() {
    this.router.navigate(['/payment/success']);
  }

  navigateToPaymentFailed() {
    this.router.navigate(['/payment/failed']);
  }

  // Sample data for testing
  sampleInvoiceToken = '8b448b09-98c6-467a-a74d-97f109167fd1';
  sampleInvoiceId = 1;

  // Direct navigation methods
  openInvoicesList() {
    window.open('http://localhost:4200/admin/invoices', '_blank');
  }

  openCreateInvoice() {
    window.open('http://localhost:4200/admin/invoices/create', '_blank');
  }

  openInvoiceDetails() {
    window.open(`http://localhost:4200/admin/invoices/${this.sampleInvoiceId}`, '_blank');
  }

  openCustomerInvoice() {
    window.open(`http://localhost:4200/invoice/${this.sampleInvoiceToken}`, '_blank');
  }

  openPaymentSuccess() {
    window.open('http://localhost:4200/payment/success?invoiceNumber=%23123&amount=100', '_blank');
  }

  openPaymentFailed() {
    window.open('http://localhost:4200/payment/failed', '_blank');
  }
}
