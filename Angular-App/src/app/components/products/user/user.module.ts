import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule } from '@angular/forms';

import { ProductDetailsComponent } from './product-details/product-details.component';
import { UserRoutingModule } from './user-routing.module';
import { ReviewCreateComponent } from './review-create/review-create.component';
import { ProductReviewsComponent } from './product-reviews/product-reviews.component';
import { AdminModule } from '../admin/admin.module';
import { SharedModule } from '../../shared/shared.module';
import { DeleteProductModalComponent } from './delete-product-modal/delete-product-modal.component';

@NgModule({
  declarations: [
    ProductDetailsComponent,
    ReviewCreateComponent,
    ProductReviewsComponent,
    DeleteProductModalComponent
  ],
  imports: [
    CommonModule,
    ReactiveFormsModule,
    UserRoutingModule,
    AdminModule,
    SharedModule
  ],
  exports: [
    ProductDetailsComponent,
    ReviewCreateComponent,
    ProductReviewsComponent
  ]
})
export class UserModule { }
