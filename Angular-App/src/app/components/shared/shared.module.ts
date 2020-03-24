
import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';
// import { FontAwesomeModule } from '@fortawesome/angular-fontawesome';
import { RouterModule } from '@angular/router';

import { NavigationComponent } from './navigation/navigation.component';
import { NotFoundComponent } from './not-found/not-found.component';
import { ScrollDirective } from './navigation/scroll-directive/scroll.directive';
import { AuthenticateModule } from '../authentication/authenticate.module';

@NgModule({
  declarations: [
    NavigationComponent,
    NotFoundComponent,
    ScrollDirective,
  ],
  imports: [
    CommonModule,
    RouterModule,
    AuthenticateModule
  ],
  exports: [
    NavigationComponent,
    NotFoundComponent
  ]
})
export class SharedModule { }
