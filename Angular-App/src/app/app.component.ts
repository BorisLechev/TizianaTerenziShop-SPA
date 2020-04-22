import { Component, OnInit } from '@angular/core';
import { HubConnectionBuilder, HubConnection } from '@microsoft/signalr';
import * as signalR from '@microsoft/signalr';
import { Store } from '@ngrx/store';
import { ToastrService } from 'ngx-toastr';

import { environment } from 'src/environments/environment';
import { ProductsService } from './core/services/products/products.service';
import { AuthenticationService } from './core/services/authentication/authentication.service';
import { OrdersService } from './core/services/orders/orders.service';
import { AppState } from './core/store/app.state';
import { ProductModel } from './components/shared/models/Product';
import { CreateProduct, AddProductReview } from './core/store/products/products.actions';
import { Review } from './components/shared/models/Review';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.scss']
})
export class AppComponent implements OnInit {
  private readonly signalREndpoint = `${environment.apiBaseUrl}notify`;
  private hubConnection: HubConnection;
  title = 'TizianaTerenzi-Angular-App';

  constructor(
    private productsService: ProductsService,
    private authenticationService: AuthenticationService,
    private ordersService: OrdersService,
    private store: Store<AppState>,
    private toastr: ToastrService
  ) { }

  ngOnInit() {
    this.productsService.getAllProducts();

    if (this.authenticationService.isAuthenticated() && !this.authenticationService.isAdmin()) {
      this.ordersService.getUserOrders();
    }

    if (this.authenticationService.isAdmin()) {
      this.ordersService.getPendingOrders();
      this.ordersService.getApprovedOrders();
    }

    this.hubConnection = new HubConnectionBuilder()
      .withUrl(this.signalREndpoint)
      .configureLogging(signalR.LogLevel.Information)
      .build();

    this.hubConnection
      .start()
      .catch(error => console.error(error.toString()));

    this.hubConnection
      .on('BroadcastProduct', (product: ProductModel) => {
        product.reviews = [];
        this.store.dispatch(new CreateProduct(product));
        this.toastr.info('A new product has been added!');
      });
  }
}
