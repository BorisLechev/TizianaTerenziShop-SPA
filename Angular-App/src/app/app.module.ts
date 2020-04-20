import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { HttpClientModule, HTTP_INTERCEPTORS } from '@angular/common/http';
import { AppRoutingModule } from './app-routing.module';
import { NgbModule } from '@ng-bootstrap/ng-bootstrap';
import { StoreModule, ActionReducer } from '@ngrx/store';
import { storeLogger } from 'ngrx-store-logger';
import { ToastrModule } from 'ngx-toastr';

import { AppComponent } from './app.component';
import { AuthenticateModule } from './components/authentication/authenticate.module';
import { TokenInterceptor } from './core/interceptors/token.interceptor';
import { appReducers } from './core/store/app.reducers';

import { environment } from '../environments/environment';
import { AppState } from './core/store/app.state';
import { SharedModule } from './components/shared/shared.module';
import { HomeModule } from './components/home/home.module';
import { AdminModule } from './components/admin/admin.module';
import { FormsModule } from '@angular/forms';
import { PaymentComponent } from './components/payment/payment.component';
import { AboutUsComponent } from './components/about-us/about-us.component';
import { MDBBootstrapModule } from 'angular-bootstrap-md';
import { CartComponent } from './components/cart/cart.component';
import { ContactsComponent } from './components/contacts/contacts.component';

export function logger(reducer: ActionReducer<AppState>): any {
  return storeLogger()(reducer);
}

export const metaReducers = environment.production ? [] : [logger];

@NgModule({
  declarations: [
    AppComponent,
    CartComponent,
    PaymentComponent,
    AboutUsComponent,
    ContactsComponent,
  ],
  imports: [
    BrowserModule,
    BrowserAnimationsModule,
    HttpClientModule,
    AppRoutingModule,
    NgbModule,
    ToastrModule.forRoot(),
    MDBBootstrapModule.forRoot(),
    AuthenticateModule,
    SharedModule,
    HomeModule,
    AdminModule,
    FormsModule,
    StoreModule.forRoot(appReducers, {metaReducers})
  ],
  providers: [
    {
      provide: HTTP_INTERCEPTORS,
      useClass: TokenInterceptor,
      multi: true
    },
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
