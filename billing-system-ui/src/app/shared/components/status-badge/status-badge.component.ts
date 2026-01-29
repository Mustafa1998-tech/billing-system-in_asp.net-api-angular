import { Component, Input } from '@angular/core';
import { InvoiceStatus } from '../../../core/models/invoice.model';
import { StatusHelper } from '../../../core/utils/status-helper';

@Component({
  selector: 'app-status-badge',
  templateUrl: './status-badge.component.html',
  styleUrls: ['./status-badge.component.scss']
})
export class StatusBadgeComponent {
  @Input() status!: InvoiceStatus | string | number;
  @Input() showIcon: boolean = true;
  @Input() showText: boolean = true;
  @Input() size: 'small' | 'medium' | 'large' = 'medium';

  get badgeClass(): string {
    const baseClass = StatusHelper.getStatusBadgeClass(this.status);
    const sizeClass = `badge-${this.size}`;
    return `${baseClass} ${sizeClass}`;
  }

  get statusText(): string {
    return StatusHelper.getStatusText(this.status);
  }

  get statusIcon(): string {
    return StatusHelper.getStatusIcon(this.status);
  }

  get statusColor(): string {
    return StatusHelper.getStatusColor(this.status);
  }

  get isPaid(): boolean {
    const normalizedStatus = StatusHelper['normalizeStatus'](this.status);
    return normalizedStatus === 'Paid' || normalizedStatus === 3;
  }

  get isPending(): boolean {
    const normalizedStatus = StatusHelper['normalizeStatus'](this.status);
    return normalizedStatus === 'Pending' || normalizedStatus === 2;
  }

  get isFailed(): boolean {
    const normalizedStatus = StatusHelper['normalizeStatus'](this.status);
    return normalizedStatus === 'Failed' || normalizedStatus === 4;
  }

  get isDraft(): boolean {
    const normalizedStatus = StatusHelper['normalizeStatus'](this.status);
    return normalizedStatus === 'Draft' || normalizedStatus === 0;
  }

  get isCancelled(): boolean {
    const normalizedStatus = StatusHelper['normalizeStatus'](this.status);
    return normalizedStatus === 'Cancelled' || normalizedStatus === 5;
  }
}
