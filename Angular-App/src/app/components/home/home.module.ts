
import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';
// import { FontAwesomeModule } from '@fortawesome/angular-fontawesome';

import { HomeComponent } from './home.component';
import { TestimonialsComponent } from '../shared/testimonials/testimonials.component';

@NgModule({
  declarations: [
    HomeComponent,
    TestimonialsComponent
  ],
  imports: [
    CommonModule
  ],
  exports: [
    HomeComponent
  ]
})
export class HomeModule { }
