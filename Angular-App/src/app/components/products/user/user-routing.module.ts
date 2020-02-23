import { NgModule } from '@angular/core';
import { Route, RouterModule } from '@angular/router';

import { ProductDetailsComponent } from './product-details/product-details.component';

const fragranceRoutes: Route[] = [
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
