import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';

@Component({
  selector: 'app-payment-success',
  templateUrl: './payment-success.component.html',
  styleUrls: ['./payment-success.component.scss']
})
export class PaymentSuccessComponent implements OnInit {
  invoiceNumber = '';
  amount = 0;
  transactionId = 'txn_' + Math.random().toString(36).substr(2, 9);
  currentDate = new Date();

  constructor(private route: ActivatedRoute) {}

  ngOnInit(): void {
    this.route.queryParams.subscribe(params => {
      this.invoiceNumber = params['invoiceNumber'] || 'N/A';
      this.amount = params['amount'] || 0;
    });
  }

  downloadReceipt(): void {
    alert('Receipt download feature coming soon!');
  }
}
