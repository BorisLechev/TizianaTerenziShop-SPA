import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { HttpClientModule, HTTP_INTERCEPTORS } from '@angular/common/http';
import { AppRoutingModule } from './app-routing.module';
import { NgbModule } from '@ng-bootstrap/ng-bootstrap';
import { FontAwesomeModule } from '@fortawesome/angular-fontawesome';
import { StoreModule, ActionReducer } from '@ngrx/store';
import { storeLogger } from 'ngrx-store-logger';
import { ToastrModule } from 'ngx-toastr';

import { AppComponent } from './app.component';
import { AuthenticateModule } from './components/authentication/authenticate.module';
import { ProductsSectionComponent } from './components/products/user/products-section/products-section.component';
import { ProductCardComponent } from './components/products/user/product-card/product-card.component';
import { TokenInterceptor } from './core/interceptors/token.interceptor';
import { CartComponent } from './components/cart/cart.component';
import { appReducers } from './core/store/app.reducers';

import { environment } from '../environments/environment';
import { AppState } from './core/store/app.state';
import { SharedModule } from './components/shared/shared.module';
import { HomeModule } from './components/home/home.module';
import { AdminModule } from './components/products/admin/admin.module';
import { FormsModule } from '@angular/forms';
import { PaymentComponent } from './components/payment/payment.component';

export function logger(reducer: ActionReducer<AppState>): any {
  return storeLogger()(reducer);
}

export const metaReducers = environment.production ? [] : [logger];

@NgModule({
  declarations: [
    AppComponent,
    ProductsSectionComponent,
    ProductCardComponent,
    CartComponent,
    PaymentComponent,
  ],
  imports: [
    BrowserModule,
    BrowserAnimationsModule,
    FontAwesomeModule,
    HttpClientModule,
    AppRoutingModule,
    NgbModule,
    ToastrModule.forRoot(),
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
