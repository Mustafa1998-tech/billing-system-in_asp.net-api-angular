import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { InvoiceService } from '../../../../core/services/invoice.service';

@Component({
  selector: 'app-invoice-create',
  templateUrl: './invoice-create.component.html',
  styleUrls: ['./invoice-create.component.scss']
})
export class InvoiceCreateComponent {
  invoiceForm: FormGroup;
  loading = false;
  error = '';

  constructor(
    private fb: FormBuilder,
    private invoiceService: InvoiceService,
    private router: Router
  ) {
    this.invoiceForm = this.fb.group({
      customerName: ['', Validators.required],
      customerEmail: ['', [Validators.required, Validators.email]],
      amount: ['', [Validators.required, Validators.min(1)]],
      dueDate: ['', Validators.required],
      notes: ['']
    });
  }

  saveDraft(): void {
    if (this.invoiceForm.invalid) {
      this.markFormGroupTouched(this.invoiceForm);
      return;
    }

    this.loading = true;
    this.error = '';

    this.invoiceService.createInvoice(this.invoiceForm.value).subscribe({
      next: () => {
        this.router.navigate(['/admin/invoices']);
      },
      error: (err) => {
        this.error = 'Failed to save draft';
        this.loading = false;
      }
    });
  }

  issueInvoice(): void {
    if (this.invoiceForm.invalid) {
      this.markFormGroupTouched(this.invoiceForm);
      return;
    }

    this.loading = true;
    this.error = '';

    this.invoiceService.createInvoice(this.invoiceForm.value).subscribe({
      next: (invoice) => {
        // Issue the invoice
        this.invoiceService.issueInvoice(invoice.id).subscribe({
          next: () => {
            this.router.navigate(['/admin/invoices']);
          },
          error: (err) => {
            this.error = 'Failed to issue invoice';
            this.loading = false;
          }
        });
      },
      error: (err) => {
        this.error = 'Failed to create invoice';
        this.loading = false;
      }
    });
  }

  cancel(): void {
    this.router.navigate(['/admin/invoices']);
  }

  private markFormGroupTouched(formGroup: FormGroup): void {
    Object.keys(formGroup.controls).forEach(key => {
      const control = formGroup.get(key);
      control?.markAsTouched();
    });
  }

  get customerName() { return this.invoiceForm.get('customerName'); }
  get customerEmail() { return this.invoiceForm.get('customerEmail'); }
  get amount() { return this.invoiceForm.get('amount'); }
  get dueDate() { return this.invoiceForm.get('dueDate'); }
}
