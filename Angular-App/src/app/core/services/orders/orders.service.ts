import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Store, select } from '@ngrx/store';
import { Router } from '@angular/router';

import { ProductInCartModel } from 'src/app/components/shared/models/ProductInTheCart';
import { ResponseDataModel } from 'src/app/components/shared/models/ResponseDataModel';
import { AppState } from '../../store/app.state';
import { ClearCart } from '../../store/cart/cart.actions';
import { SubmitOrder, GetUserOrders } from '../../store/orders/orders.actions';
import { OrderModel } from 'src/app/components/shared/models/Order';
import { GetRequestBegin, GetRequestEnd } from '../../store/http/http.actions';

@Injectable({
  providedIn: 'root'
})
export class OrdersService {
  private readonly baseUrl = 'https://localhost:44301/api/orders/';

  constructor(
    private http: HttpClient,
    private store: Store<AppState>,
    private router: Router
  ) { }

  submitOrder(products: ProductInCartModel[]) {
    return this.http
      .post(this.baseUrl + 'create', {orderProducts: products})
      .subscribe((res: ResponseDataModel) => {
        this.store.dispatch(new SubmitOrder(res.data));
        this.store.dispatch(new ClearCart());
        this.router.navigate(['/orders/my']);
      });
  }

  getUserOrders() {
    return this.http
    .get<OrderModel[]>(this.baseUrl + 'my')
    .subscribe(orders => {
      this.store.dispatch(new GetUserOrders(orders));
    });
  }
}
