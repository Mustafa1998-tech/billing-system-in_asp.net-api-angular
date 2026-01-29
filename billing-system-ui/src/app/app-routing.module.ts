import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AuthGuard } from './core/guards/auth.guard';

// Auth
import { LoginComponent } from './features/auth/login/login.component';

// Admin
import { DashboardComponent } from './features/admin/dashboard/dashboard.component';
import { InvoiceListComponent } from './features/admin/invoices/invoice-list/invoice-list.component';
import { InvoiceCreateComponent } from './features/admin/invoices/invoice-create/invoice-create.component';
import { InvoiceDetailsComponent } from './features/admin/invoices/invoice-details/invoice-details.component';

// Customer
import { InvoiceViewComponent } from './features/customer/invoice-view/invoice-view.component';
import { CustomerInvoicesComponent } from './features/customer/customer-invoices/customer-invoices.component';
import { PaymentSuccessComponent } from './features/customer/payment-success/payment-success.component';
import { PaymentFailedComponent } from './features/customer/payment-failed/payment-failed.component';

const routes: Routes = [
  { path: '', redirectTo: '/login', pathMatch: 'full' },
  { path: 'login', component: LoginComponent },
  
  // Admin routes (protected)
  {
    path: 'admin',
    canActivate: [AuthGuard],
    children: [
      { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
      { path: 'dashboard', component: DashboardComponent },
      { path: 'invoices', component: InvoiceListComponent },
      { path: 'invoices/create', component: InvoiceCreateComponent },
      { path: 'invoices/:id', component: InvoiceDetailsComponent }
    ]
  },
  
  // Customer routes (protected)
  {
    path: 'customer',
    canActivate: [AuthGuard],
    children: [
      { path: '', redirectTo: 'invoices', pathMatch: 'full' },
      { path: 'invoices', component: CustomerInvoicesComponent }
    ]
  },
  
  // Customer routes (public)
  { path: 'invoice/:token', component: InvoiceViewComponent },
  { path: 'payment/success', component: PaymentSuccessComponent },
  { path: 'payment/failed', component: PaymentFailedComponent },
  
  // Fallback
  { path: '**', redirectTo: '/login' }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
