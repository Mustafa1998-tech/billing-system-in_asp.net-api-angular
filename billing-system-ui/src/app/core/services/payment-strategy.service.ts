import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class PaymentStrategyService {
  private apiUrl = environment.apiUrl;

  constructor(private http: HttpClient) {}

  // Get available payment methods
  getPaymentMethods(): Observable<string[]> {
    return this.http.get<string[]>(`${this.apiUrl}/payments/methods`);
  }

  // Process payment with specific strategy
  processPayment(invoiceToken: string, paymentMethod: string, amount: number): Observable<any> {
    return this.http.post(`${this.apiUrl}/payments/process`, {
      invoiceToken,
      paymentMethod,
      amount,
      metadata: {}
    });
  }

  // Get payment strategies info
  getPaymentStrategies(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/payments/strategies`);
  }
}
