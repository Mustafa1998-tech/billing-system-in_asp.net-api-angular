import { Component, OnInit } from '@angular/core';
import { InvoiceService } from '../../../core/services/invoice.service';
import { Invoice, InvoiceStats } from '../../../core/models/invoice.model';

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.scss']
})
export class DashboardComponent implements OnInit {
  stats: InvoiceStats = {
    totalRevenue: 0,
    unpaidCount: 0,
    pendingCount: 0,
    failedCount: 0
  };
  
  recentInvoices: Invoice[] = [];
  chartData: any;
  loading = true;

  constructor(private invoiceService: InvoiceService) {}

  ngOnInit(): void {
    this.loadStats();
    this.loadRecentInvoices();
    this.loadChartData();
  }

  loadStats(): void {
    this.invoiceService.getStats().subscribe({
      next: (stats) => {
        this.stats = stats;
      },
      error: (err) => {
        console.error('Error loading stats:', err);
      }
    });
  }

  loadRecentInvoices(): void {
    this.invoiceService.getInvoices().subscribe({
      next: (invoices) => {
        this.recentInvoices = invoices.slice(0, 5);
        this.loading = false;
      },
      error: (err) => {
        console.error('Error loading invoices:', err);
        this.loading = false;
      }
    });
  }

  loadChartData(): void {
    this.invoiceService.getRevenueChart(7).subscribe({
      next: (data) => {
        this.chartData = data;
      },
      error: (err) => {
        console.error('Error loading chart data:', err);
      }
    });
  }
}
