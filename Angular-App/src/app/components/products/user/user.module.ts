import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ProductDetailsComponent } from './product-details/product-details.component';
import { UserRoutingModule } from './user-routing.module';

@NgModule({
  declarations: [ProductDetailsComponent],
  imports: [
    CommonModule,
    UserRoutingModule,
    UserRoutingModule
  ]
})
export class UserModule { }
