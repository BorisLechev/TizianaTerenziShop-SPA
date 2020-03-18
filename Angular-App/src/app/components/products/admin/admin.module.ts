import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule } from '@angular/forms';

import { CreateProductComponent } from './create-product/create-product.component';
import { AdminRoutingModule } from './admin-routing.module';
import { FileUploadComponent } from './file-upload/file-upload.component';

@NgModule({
  declarations: [CreateProductComponent, FileUploadComponent],
  imports: [
    CommonModule,
    ReactiveFormsModule,
    AdminRoutingModule
  ]
})
export class AdminModule { }
