import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Store, select } from '@ngrx/store';
import { Router } from '@angular/router';

import { ProductInCartModel } from 'src/app/components/shared/models/ProductInTheCart';
import { ResponseDataModel } from 'src/app/components/shared/models/ResponseDataModel';
import { AppState } from '../../store/app.state';
import { ClearCart } from '../../store/cart/cart.actions';
import { SubmitOrder, GetUserOrders, GetPendingOrders, GetApprovedOrders, ApproveOrder } from '../../store/orders/orders.actions';
import { OrderModel } from 'src/app/components/shared/models/Order';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class OrdersService {
  private ordersRequestMade: boolean;
  private readonly baseUrl = `${environment.apiBaseUrl}`;

  constructor(
    private http: HttpClient,
    private store: Store<AppState>,
    private router: Router
  ) {
    this.store
        .pipe(select(state => state.http.ordersRequestMade))
        .subscribe(data => {
          this.ordersRequestMade = data;
        });
  }

  submitOrder(products: ProductInCartModel[]) {
    return this.http
      .post(this.baseUrl + 'orders/create', {orderProducts: products})
      .subscribe((res: ResponseDataModel) => {
        this.store.dispatch(new SubmitOrder(res.data));
        this.store.dispatch(new ClearCart());
        this.router.navigate(['/orders/my']);
      });
  }

  getUserOrders() {
    this.http
    .get<OrderModel[]>(this.baseUrl + 'orders/my')
    .subscribe(orders => {
      this.store.dispatch(new GetUserOrders(orders));
    });
  }

  getPendingOrders() {
    this.http
    .get<OrderModel[]>(this.baseUrl + 'admin/orders/pending')
    .subscribe(orders => {
      this.store.dispatch(new GetPendingOrders(orders));
    });
  }

  getApprovedOrders() {
    this.http
    .get<OrderModel[]>(this.baseUrl + 'admin/orders/approved')
    .subscribe(orders => {
      this.store.dispatch(new GetApprovedOrders(orders));
    });
  }

  approveOrder(id: string) {
    this.store.dispatch(new ApproveOrder(id));
    this.http
      .put(this.baseUrl + `admin/orders/approve/${id}`, {})
      .subscribe();
  }
}
