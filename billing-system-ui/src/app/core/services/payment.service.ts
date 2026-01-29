import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Payment, PaymentIntentRequest, PaymentIntentResponse } from '../models/payment.model';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class PaymentService {
  private apiUrl = environment.apiUrl;
  public stripePublishableKey = environment.stripePublishableKey;

  constructor(private http: HttpClient) {}

  createPaymentIntent(request: PaymentIntentRequest): Observable<PaymentIntentResponse> {
    return this.http.post<PaymentIntentResponse>(`${this.apiUrl}/payments/create-intent`, request);
  }

  getPaymentsByInvoice(invoiceId: number): Observable<Payment[]> {
    return this.http.get<Payment[]>(`${this.apiUrl}/payments/invoice/${invoiceId}`);
  }

  getPayment(id: number): Observable<Payment> {
    return this.http.get<Payment>(`${this.apiUrl}/payments/${id}`);
  }

  // Mock payment success (for testing without real gateway)
  mockPaymentSuccess(invoiceToken: string): Observable<any> {
    return this.http.post(`${this.apiUrl}/payments/mock-success`, { invoiceToken });
  }

  // Process payment with specific payment method
  processPayment(invoiceToken: string, paymentMethod: string = 'Mock', amount: number): Observable<any> {
    return this.http.post(`${this.apiUrl}/payments/process`, {
      invoiceToken,
      paymentMethod,
      amount,
      metadata: {}
    });
  }

  // Get available payment methods
  getPaymentMethods(): Observable<string[]> {
    return this.http.get<string[]>(`${this.apiUrl}/payments/methods`);
  }

  // Refund payment
  refundPayment(paymentId: number, amount: number): Observable<any> {
    return this.http.post(`${this.apiUrl}/payments/refund`, {
      paymentId,
      amount
    });
  }
}
