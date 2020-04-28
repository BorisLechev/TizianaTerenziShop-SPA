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
import { MDBBootstrapModule } from 'angular-bootstrap-md';

import { environment } from '../environments/environment';
import { AppState } from './core/store/app.state';
import { SharedModule } from './components/shared/shared.module';
import { HomeModule } from './components/home/home.module';
import { AdminModule } from './components/admin/admin.module';
import { FormsModule } from '@angular/forms';
import { PaymentComponent } from './components/payment/payment.component';
import { AboutUsModule } from './components/about-us/about-us.module';
import { ContactsModule } from './components/contacts/contacts.module';
import { CartModule } from './components/cart/cart.module';
import { ResponseInterceptor } from './core/interceptors/response.interceptor';

export function logger(reducer: ActionReducer<AppState>): any {
  return storeLogger()(reducer);
}

export const metaReducers = environment.production ? [] : [logger];

@NgModule({
  declarations: [
    AppComponent,
    PaymentComponent,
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
    AboutUsModule,
    ContactsModule,
    CartModule,
    FormsModule,
    StoreModule.forRoot(appReducers, {metaReducers})
  ],
  providers: [
    {
      provide: HTTP_INTERCEPTORS,
      useClass: TokenInterceptor,
      multi: true
    },
    {
      provide: HTTP_INTERCEPTORS,
      useClass: ResponseInterceptor,
      multi: true
    }
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
