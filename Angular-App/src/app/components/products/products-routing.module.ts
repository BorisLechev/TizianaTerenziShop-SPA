import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { ProductDetailsComponent } from './product-details/product-details.component';

const productRoutes: Routes = [
  { path: '', redirectTo: '/home', pathMatch: 'full' },
  { path: 'product/details/:id', component: ProductDetailsComponent },
  { path: '**', redirectTo: '/home' }
];

@NgModule({
  declarations: [],
  imports: [
    RouterModule.forChild(productRoutes),
  ],
  exports: [
    RouterModule
  ]
})
export class ProductsRoutingModule { }
