import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormsModule } from '@angular/forms';
import { NgSelectModule } from '@ng-select/ng-select';

import { CreateProductComponent } from './create-product/create-product.component';
import { EditProductComponent } from './edit-product/edit-product.component';
import { AdminRoutingModule } from './admin-routing.module';
import { FileUploadComponent } from './file-upload/file-upload.component';
import { SharedModule } from '../shared/shared.module';
import { CreateNoteComponent } from './create-note/create-note.component';

@NgModule({
  declarations: [
    CreateProductComponent,
    EditProductComponent,
    FileUploadComponent,
    CreateNoteComponent
  ],
  imports: [
    CommonModule,
    ReactiveFormsModule,
    FormsModule,
    AdminRoutingModule,
    NgSelectModule,
    SharedModule
  ],
  exports: [
    CreateProductComponent,
    EditProductComponent,
    FileUploadComponent
  ]
})
export class AdminModule { }
