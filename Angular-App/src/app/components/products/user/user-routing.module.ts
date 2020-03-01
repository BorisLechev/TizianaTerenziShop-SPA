import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { ProductDetailsComponent } from './product-details/product-details.component';

const fragranceRoutes: Routes = [
  { path: '', redirectTo: '/home', pathMatch: 'full' },
  { path: 'fragrance/details/:id', component: ProductDetailsComponent },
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
export class UserRoutingModule { }
