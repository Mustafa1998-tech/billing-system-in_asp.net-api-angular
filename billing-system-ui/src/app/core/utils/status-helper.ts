import { InvoiceStatus } from '../models/invoice.model';

export class StatusHelper {
  static getStatusText(status: InvoiceStatus | string | number): string {
    // Handle different types of status values
    const statusValue = this.normalizeStatus(status);
    
    switch (statusValue) {
      case 'Draft':
      case 0:
        return 'مسودة';
      case 'Issued':
      case 1:
        return 'صادرة';
      case 'Pending':
      case 2:
        return 'قيد الانتظار';
      case 'Paid':
      case 3:
        return 'مدفوعة';
      case 'Failed':
      case 4:
        return 'فشلت';
      case 'Cancelled':
      case 5:
        return 'ملغاة';
      default:
        return statusValue.toString();
    }
  }

  static getStatusColor(status: InvoiceStatus | string | number): string {
    const statusValue = this.normalizeStatus(status);
    
    switch (statusValue) {
      case 'Draft':
      case 0:
        return '#6c757d'; // Gray
      case 'Issued':
      case 1:
        return '#17a2b8'; // Cyan
      case 'Pending':
      case 2:
        return '#ffc107'; // Yellow
      case 'Paid':
      case 3:
        return '#28a745'; // Green
      case 'Failed':
      case 4:
        return '#dc3545'; // Red
      case 'Cancelled':
      case 5:
        return '#6f42c1'; // Purple
      default:
        return '#6c757d'; // Gray
    }
  }

  static getStatusBadgeClass(status: InvoiceStatus | string | number): string {
    const statusValue = this.normalizeStatus(status);
    
    switch (statusValue) {
      case 'Draft':
      case 0:
        return 'badge-secondary';
      case 'Issued':
      case 1:
        return 'badge-info';
      case 'Pending':
      case 2:
        return 'badge-warning';
      case 'Paid':
      case 3:
        return 'badge-success';
      case 'Failed':
      case 4:
        return 'badge-danger';
      case 'Cancelled':
      case 5:
        return 'badge-purple';
      default:
        return 'badge-secondary';
    }
  }

  static getStatusIcon(status: InvoiceStatus | string | number): string {
    const statusValue = this.normalizeStatus(status);
    
    switch (statusValue) {
      case 'Draft':
      case 0:
        return '📝'; // Draft icon
      case 'Issued':
      case 1:
        return '📤'; // Sent icon
      case 'Pending':
      case 2:
        return '⏳'; // Waiting icon
      case 'Paid':
      case 3:
        return '✅'; // Success icon
      case 'Failed':
      case 4:
        return '❌'; // Failed icon
      case 'Cancelled':
      case 5:
        return '🚫'; // Cancelled icon
      default:
        return '❓'; // Unknown icon
    }
  }

  private static normalizeStatus(status: InvoiceStatus | string | number): string | number {
    // If it's already a string enum value, return as is
    if (typeof status === 'string' && isNaN(Number(status))) {
      return status;
    }
    
    // If it's a number, return as is
    if (typeof status === 'number') {
      return status;
    }
    
    // If it's a string number, convert to number
    if (typeof status === 'string' && !isNaN(Number(status))) {
      return Number(status);
    }
    
    // Default fallback
    return status;
  }

  static getAllStatuses(): Array<{ value: InvoiceStatus; text: string; color: string; icon: string }> {
    return [
      { value: InvoiceStatus.Draft, text: 'مسودة', color: '#6c757d', icon: '📝' },
      { value: InvoiceStatus.Issued, text: 'صادرة', color: '#17a2b8', icon: '📤' },
      { value: InvoiceStatus.Pending, text: 'قيد الانتظار', color: '#ffc107', icon: '⏳' },
      { value: InvoiceStatus.Paid, text: 'مدفوعة', color: '#28a745', icon: '✅' },
      { value: InvoiceStatus.Failed, text: 'فشلت', color: '#dc3545', icon: '❌' },
      { value: InvoiceStatus.Cancelled, text: 'ملغاة', color: '#6f42c1', icon: '🚫' }
    ];
  }
}
