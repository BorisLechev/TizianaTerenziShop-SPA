import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { CreateProductComponent } from './create-product/create-product.component';
import { EditProductComponent } from './edit-product/edit-product.component';
import { CreateNoteComponent } from './create-note/create-note.component';
import { PendingOrdersComponent } from './pending-orders/pending-orders.component';
import { ApprovedOrdersComponent } from './approved-orders/approved-orders.component';
import { DiscountCodesComponent } from './discount-codes/discount-codes.component';

const fragranceRoutes: Routes = [
  { path: '', redirectTo: '/home', pathMatch: 'full' },
  { path: 'product/create', component: CreateProductComponent },
  { path: 'product/edit/:id', component: EditProductComponent },
  { path: 'orders/pending', component: PendingOrdersComponent },
  { path: 'orders/approved', component: ApprovedOrdersComponent },
  { path: 'discount/codes', component: DiscountCodesComponent },
  { path: 'note/create', component: CreateNoteComponent },
  { path: '**', redirectTo: '/home' }
];

@NgModule({
  declarations: [],
  imports: [
    RouterModule.forChild(fragranceRoutes),
  ],
  exports: [
    RouterModule
  ]
})
export class AdminRoutingModule { }
