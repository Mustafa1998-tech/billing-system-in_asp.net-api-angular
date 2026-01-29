import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { InvoiceService } from '../../../../core/services/invoice.service';
import { PaymentService } from '../../../../core/services/payment.service';
import { Invoice } from '../../../../core/models/invoice.model';
import { Payment } from '../../../../core/models/payment.model';

@Component({
  selector: 'app-invoice-details',
  templateUrl: './invoice-details.component.html',
  styleUrls: ['./invoice-details.component.scss']
})
export class InvoiceDetailsComponent implements OnInit {
  invoice: Invoice | null = null;
  payments: Payment[] = [];
  loading = true;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private invoiceService: InvoiceService,
    private paymentService: PaymentService
  ) {}

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.loadInvoice(id);
    this.loadPayments(id);
  }

  loadInvoice(id: number): void {
    this.invoiceService.getInvoice(id).subscribe({
      next: (invoice) => {
        this.invoice = invoice;
        this.loading = false;
      },
      error: (err) => {
        console.error('Error loading invoice:', err);
        this.loading = false;
      }
    });
  }

  loadPayments(invoiceId: number): void {
    this.paymentService.getPaymentsByInvoice(invoiceId).subscribe({
      next: (payments) => {
        this.payments = payments;
      },
      error: (err) => {
        console.error('Error loading payments:', err);
      }
    });
  }

  cancelInvoice(): void {
    if (!this.invoice || !confirm('Are you sure you want to cancel this invoice?')) {
      return;
    }

    this.invoiceService.cancelInvoice(this.invoice.id).subscribe({
      next: () => {
        this.router.navigate(['/admin/invoices']);
      },
      error: (err) => {
        console.error('Error canceling invoice:', err);
      }
    });
  }

  goBack(): void {
    this.router.navigate(['/admin/invoices']);
  }

  copyInvoiceLink(): void {
    if (!this.invoice?.token) return;
    const link = `${window.location.origin}/invoice/${this.invoice.token}`;
    navigator.clipboard.writeText(link);
    alert('Invoice link copied to clipboard!');
  }
}
