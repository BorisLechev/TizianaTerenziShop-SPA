import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';
import { RouterModule } from '@angular/router';

import { NavigationComponent } from './navigation/navigation.component';
import { NotFoundComponent } from './not-found/not-found.component';
import { ScrollDirective } from './navigation/scroll-directive/scroll.directive';
import { AuthenticateModule } from '../authentication/authenticate.module';
import { MDBBootstrapModule } from 'angular-bootstrap-md';
import { ClickDirective } from './navigation/click-directive/click.directive';
import { TestimonialsComponent } from './testimonials/testimonials.component';
import { SubscribeNewsletterComponent } from './subscribe-newsletter/subscribe-newsletter.component';
import { ReactiveFormsModule, FormsModule } from '@angular/forms';

@NgModule({
  declarations: [
    NavigationComponent,
    NotFoundComponent,
    TestimonialsComponent,
    ScrollDirective,
    ClickDirective,
    SubscribeNewsletterComponent,
  ],
  imports: [
    CommonModule,
    ReactiveFormsModule,
    FormsModule,
    RouterModule,
    AuthenticateModule,
    MDBBootstrapModule.forRoot()
  ],
  exports: [
    NavigationComponent,
    NotFoundComponent,
    TestimonialsComponent,
    SubscribeNewsletterComponent
  ]
})
export class SharedModule { }
