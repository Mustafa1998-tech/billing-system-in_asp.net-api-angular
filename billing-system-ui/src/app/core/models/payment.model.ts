export enum PaymentStatus {
  Initiated = 'Initiated',
  Processing = 'Processing',
  Succeeded = 'Succeeded',
  Failed = 'Failed',
  Refunded = 'Refunded'
}

export interface Payment {
  id: number;
  invoiceId: number;
  amount: number;
  status: PaymentStatus;
  transactionId?: string;
  gatewayResponse?: string;
  createdAt: Date;
  completedAt?: Date;
}

export interface PaymentIntentRequest {
  invoiceToken: string;
}

export interface PaymentIntentResponse {
  paymentIntentId: string;
  clientSecret: string;
  amount: number;
}

export interface PaymentRequest {
  invoiceToken: string;
  amount: number;
  paymentMethod?: string;
  metadata?: Record<string, string>;
}

export interface PaymentResult {
  success: boolean;
  message: string;
  transactionId?: string;
  paymentIntentId?: string;
  clientSecret?: string;
  status: PaymentStatus;
  completedAt?: Date;
  metadata?: Record<string, any>;
}

export interface PaymentMetrics {
  totalCount: number;
  totalAmount: number;
  successfulCount: number;
  successfulAmount: number;
  failedCount: number;
  failedAmount: number;
  pendingCount: number;
  pendingAmount: number;
  averageProcessingTime?: number; // in minutes
}
