import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { InvoiceService } from '../../../core/services/invoice.service';
import { PaymentService } from '../../../core/services/payment.service';
import { Invoice } from '../../../core/models/invoice.model';

@Component({
  selector: 'app-invoice-view',
  templateUrl: './invoice-view.component.html',
  styleUrls: ['./invoice-view.component.scss']
})
export class InvoiceViewComponent implements OnInit {
  invoice: Invoice | null = null;
  loading = true;
  processing = false;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private invoiceService: InvoiceService,
    private paymentService: PaymentService
  ) {}

  ngOnInit(): void {
    const token = this.route.snapshot.paramMap.get('token');
    if (token) {
      this.loadInvoice(token);
    }
  }

  loadInvoice(token: string): void {
    this.invoiceService.getInvoiceByToken(token).subscribe({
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

  payNow(): void {
    if (!this.invoice?.token) return;

    this.processing = true;

    // Mock payment success (in real app, redirect to Stripe)
    this.paymentService.mockPaymentSuccess(this.invoice.token).subscribe({
      next: () => {
        this.router.navigate(['/payment/success'], {
          queryParams: {
            invoiceNumber: this.invoice?.invoiceNumber,
            amount: this.invoice?.amount
          }
        });
      },
      error: (err) => {
        this.router.navigate(['/payment/failed']);
      }
    });
  }

  get isPaid(): boolean {
    return this.invoice?.status === 'Paid';
  }

  get isCancelled(): boolean {
    return this.invoice?.status === 'Cancelled';
  }

  get canPay(): boolean {
    return !this.isPaid && !this.isCancelled;
  }
}
