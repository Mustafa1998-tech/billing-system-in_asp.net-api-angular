import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { StatusBadgeComponent } from './components/status-badge/status-badge.component';
import { NavbarComponent } from './components/navbar/navbar.component';
import { QuickNavComponent } from './components/quick-nav/quick-nav.component';

@NgModule({
  declarations: [
    StatusBadgeComponent,
    NavbarComponent,
    QuickNavComponent
  ],
  imports: [
    CommonModule,
    FormsModule
  ],
  exports: [
    CommonModule,
    FormsModule,
    StatusBadgeComponent,
    NavbarComponent,
    QuickNavComponent
  ]
})
export class SharedModule { }
