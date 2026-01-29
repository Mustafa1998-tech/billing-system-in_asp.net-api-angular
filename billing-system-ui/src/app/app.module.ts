import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { HttpClientModule, HTTP_INTERCEPTORS } from '@angular/common/http';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { CoreModule } from './core/core.module';
import { SharedModule } from './shared/shared.module';

// Interceptors
import { JwtInterceptor } from './core/interceptors/jwt.interceptor';

// Auth Components
import { LoginComponent } from './features/auth/login/login.component';

// Admin Components
import { DashboardComponent } from './features/admin/dashboard/dashboard.component';
import { InvoiceListComponent } from './features/admin/invoices/invoice-list/invoice-list.component';
import { InvoiceCreateComponent } from './features/admin/invoices/invoice-create/invoice-create.component';
import { InvoiceDetailsComponent } from './features/admin/invoices/invoice-details/invoice-details.component';

// Customer Components
import { InvoiceViewComponent } from './features/customer/invoice-view/invoice-view.component';
import { CustomerInvoicesComponent } from './features/customer/customer-invoices/customer-invoices.component';
import { PaymentSuccessComponent } from './features/customer/payment-success/payment-success.component';
import { PaymentFailedComponent } from './features/customer/payment-failed/payment-failed.component';

@NgModule({
  declarations: [
    AppComponent,
    LoginComponent,
    DashboardComponent,
    InvoiceListComponent,
    InvoiceCreateComponent,
    InvoiceDetailsComponent,
    InvoiceViewComponent,
    CustomerInvoicesComponent,
    PaymentSuccessComponent,
    PaymentFailedComponent
  ],
  imports: [
    BrowserModule,
    BrowserAnimationsModule,
    HttpClientModule,
    FormsModule,
    ReactiveFormsModule,
    AppRoutingModule,
    CoreModule,
    SharedModule
  ],
  providers: [],
  bootstrap: [AppComponent]
})
export class AppModule { }
