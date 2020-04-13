import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { UserOrdersComponent } from './user-orders/user-orders.component';
import { OrderDetailsComponent } from './order-details/order-details.component';
import { AuthenticationGuard } from 'src/app/core/guards/authentication/authentication.guard';

const ordersRoutes: Routes = [
  { path: '', redirectTo: '/home', pathMatch: 'full' },
  { path: 'my', component: UserOrdersComponent, canLoad: [AuthenticationGuard] },
  { path: 'details/:id', component: OrderDetailsComponent },
  { path: '**', redirectTo: '/home' }
];

@NgModule({
  declarations: [],
  imports: [
    RouterModule.forChild(ordersRoutes),
  ],
  exports: [
    RouterModule
  ]
})
export class OrdersRoutingModule { }
