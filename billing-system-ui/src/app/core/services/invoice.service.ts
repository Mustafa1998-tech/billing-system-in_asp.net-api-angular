import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Invoice, CreateInvoiceRequest, InvoiceStats, InvoiceSummary, InvoiceMetrics } from '../models/invoice.model';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class InvoiceService {
  private apiUrl = environment.apiUrl;

  constructor(private http: HttpClient) {}

  getInvoices(): Observable<Invoice[]> {
    return this.http.get<Invoice[]>(`${this.apiUrl}/invoices`);
  }

  getInvoice(id: number): Observable<Invoice> {
    return this.http.get<Invoice>(`${this.apiUrl}/invoices/${id}`);
  }

  getInvoiceByToken(token: string): Observable<Invoice> {
    return this.http.get<Invoice>(`${this.apiUrl}/invoices/token/${token}`);
  }

  createInvoice(invoice: CreateInvoiceRequest): Observable<Invoice> {
    return this.http.post<Invoice>(`${this.apiUrl}/invoices`, invoice);
  }

  updateInvoice(id: number, invoice: Partial<Invoice>): Observable<Invoice> {
    return this.http.put<Invoice>(`${this.apiUrl}/invoices/${id}`, invoice);
  }

  deleteInvoice(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/invoices/${id}`);
  }

  issueInvoice(id: number): Observable<Invoice> {
    return this.http.post<Invoice>(`${this.apiUrl}/invoices/${id}/issue`, {});
  }

  cancelInvoice(id: number): Observable<Invoice> {
    return this.http.post<Invoice>(`${this.apiUrl}/invoices/${id}/cancel`, {});
  }

  getStats(): Observable<InvoiceStats> {
    return this.http.get<InvoiceStats>(`${this.apiUrl}/invoices/stats`);
  }

  getRevenueChart(days: number = 7): Observable<any> {
    return this.http.get(`${this.apiUrl}/invoices/revenue-chart?days=${days}`);
  }

  // Advanced filtering methods using backend LINQ extensions
  getInvoicesWithFilters(filters: {
    status?: string;
    customerEmail?: string;
    startDate?: Date;
    endDate?: Date;
    minAmount?: number;
    maxAmount?: number;
    searchTerm?: string;
    page?: number;
    pageSize?: number;
  }): Observable<{ items: InvoiceSummary[]; totalCount: number; page: number; pageSize: number; totalPages: number }> {
    const params = new URLSearchParams();
    
    if (filters.status) params.append('status', filters.status);
    if (filters.customerEmail) params.append('customerEmail', filters.customerEmail);
    if (filters.startDate) params.append('startDate', filters.startDate.toISOString());
    if (filters.endDate) params.append('endDate', filters.endDate.toISOString());
    if (filters.minAmount) params.append('minAmount', filters.minAmount.toString());
    if (filters.maxAmount) params.append('maxAmount', filters.maxAmount.toString());
    if (filters.searchTerm) params.append('searchTerm', filters.searchTerm);
    if (filters.page) params.append('page', filters.page.toString());
    if (filters.pageSize) params.append('pageSize', filters.pageSize.toString());
    
    return this.http.get<any>(`${this.apiUrl}/invoices/filtered?${params}`);
  }

  // Get invoice metrics
  getInvoiceMetrics(filters?: {
    startDate?: Date;
    endDate?: Date;
  }): Observable<InvoiceMetrics> {
    const params = new URLSearchParams();
    if (filters?.startDate) params.append('startDate', filters.startDate.toISOString());
    if (filters?.endDate) params.append('endDate', filters.endDate.toISOString());
    
    return this.http.get<InvoiceMetrics>(`${this.apiUrl}/invoices/metrics?${params}`);
  }

  // Get overdue invoices
  getOverdueInvoices(): Observable<Invoice[]> {
    return this.http.get<Invoice[]>(`${this.apiUrl}/invoices/overdue`);
  }

  // Get invoices due within specified days
  getInvoicesDueWithinDays(days: number): Observable<Invoice[]> {
    return this.http.get<Invoice[]>(`${this.apiUrl}/invoices/due-within/${days}`);
  }

  // Get invoices by customer email
  getInvoicesByCustomer(email: string): Observable<Invoice[]> {
    return this.http.get<Invoice[]>(`${this.apiUrl}/invoices/customer/${encodeURIComponent(email)}`);
  }
}
