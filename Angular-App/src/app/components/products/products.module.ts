import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule } from '@angular/forms';

import { ProductDetailsComponent } from './product-details/product-details.component';
import { ProductsRoutingModule } from './products-routing.module';
import { ReviewCreateComponent } from './review-create/review-create.component';
import { ProductReviewsComponent } from './product-reviews/product-reviews.component';
import { AdminModule } from '../admin/admin.module';
import { SharedModule } from '../shared/shared.module';
import { DeleteProductModalComponent } from '../admin/delete-product-modal/delete-product-modal.component';
import { ProductsSectionComponent } from './products-section/products-section.component';
import { ProductCardComponent } from './product-card/product-card.component';
import { DeleteReviewModalComponent } from './delete-review-modal/delete-review-modal.component';
import { ClickDirective } from './click-directive/click.directive';

@NgModule({
  declarations: [
    ProductsSectionComponent,
    ProductCardComponent,
    ProductDetailsComponent,
    ReviewCreateComponent,
    ProductReviewsComponent,
    DeleteProductModalComponent,
    DeleteReviewModalComponent,
    ClickDirective
  ],
  imports: [
    CommonModule,
    ReactiveFormsModule,
    ProductsRoutingModule,
    AdminModule,
    SharedModule
  ],
  exports: [
    ProductDetailsComponent,
    ReviewCreateComponent,
    ProductReviewsComponent
  ]
})
export class ProductsModule { }
