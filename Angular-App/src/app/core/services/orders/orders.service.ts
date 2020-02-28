import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Store, select } from '@ngrx/store';

import { ProductInCartModel } from 'src/app/components/shared/models/ProductInTheCart';
import { ResponseDataModel } from 'src/app/components/shared/models/ResponseDataModel';
import { AppState } from '../../store/app.state';
import { ClearCart } from '../../store/cart/cart.actions';
import { SubmitOrder } from '../../store/orders/orders.actions';

@Injectable({
  providedIn: 'root'
})
export class OrdersService {
  private readonly baseUrl = 'https://localhost:44301/api/orders/';
  private ordersRequestMade: boolean;

  constructor(
    private http: HttpClient,
    private store: Store<AppState>
    ) {
      this.store
        .pipe(select(state => state.http.ordersRequestMade))
        .subscribe(data => {
          this.ordersRequestMade = data;
        });
     }

  submitOrder(products: ProductInCartModel[]) {
    return this.http
      .post(this.baseUrl + 'submit', {orderProducts: products})
      .subscribe((res: ResponseDataModel) => {
        this.store.dispatch(new SubmitOrder(res.data));
        this.store.dispatch(new ClearCart());
      });
  }
}
