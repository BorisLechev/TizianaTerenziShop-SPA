import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';
import { RouterModule } from '@angular/router';

import { NavigationComponent } from './navigation/navigation.component';
import { NotFoundComponent } from './not-found/not-found.component';
import { ScrollDirective } from './navigation/scroll-directive/scroll.directive';
import { AuthenticateModule } from '../authentication/authenticate.module';
import { MDBBootstrapModule } from 'angular-bootstrap-md';
import { ClickDirective } from './navigation/click-directive/click.directive';

@NgModule({
  declarations: [
    NavigationComponent,
    NotFoundComponent,
    ScrollDirective,
    ClickDirective,
  ],
  imports: [
    CommonModule,
    RouterModule,
    AuthenticateModule,
    MDBBootstrapModule.forRoot()
  ],
  exports: [
    NavigationComponent,
    NotFoundComponent
  ]
})
export class SharedModule { }
