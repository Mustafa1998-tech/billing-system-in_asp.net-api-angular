import { Component } from '@angular/core';
import { Router } from '@angular/router';

@Component({
  selector: 'app-payment-failed',
  templateUrl: './payment-failed.component.html',
  styleUrls: ['./payment-failed.component.scss']
})
export class PaymentFailedComponent {
  constructor(private router: Router) {}

  tryAgain(): void {
    window.history.back();
  }

  contactSupport(): void {
    window.location.href = 'mailto:support@example.com';
  }
}
