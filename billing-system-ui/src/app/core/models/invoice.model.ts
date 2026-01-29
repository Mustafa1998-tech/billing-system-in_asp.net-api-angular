export enum InvoiceStatus {
  Draft = 'Draft',
  Issued = 'Issued',
  Pending = 'Pending',
  Paid = 'Paid',
  Failed = 'Failed',
  Cancelled = 'Cancelled'
}

export interface Invoice {
  id: number;
  invoiceNumber: string;
  customerName: string;
  customerEmail: string;
  amount: number;
  status: InvoiceStatus;
  dueDate: Date;
  createdAt: Date;
  paidAt?: Date;
  notes?: string;
  token?: string;
}

export interface CreateInvoiceRequest {
  customerName: string;
  customerEmail: string;
  amount: number;
  dueDate: Date;
  notes?: string;
}

export interface InvoiceStats {
  totalRevenue: number;
  unpaidCount: number;
  pendingCount: number;
  failedCount: number;
}

export interface InvoiceSummary {
  id: number;
  invoiceNumber: string;
  customerName: string;
  customerEmail: string;
  amount: number;
  status: InvoiceStatus;
  dueDate: Date;
  createdAt: Date;
  paidAt?: Date;
  daysOverdue?: number;
}

export interface InvoiceMetrics {
  totalCount: number;
  totalAmount: number;
  paidCount: number;
  paidAmount: number;
  unpaidCount: number;
  unpaidAmount: number;
  pendingCount: number;
  pendingAmount: number;
  overdueCount: number;
  overdueAmount: number;
}
