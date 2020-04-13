import { Component, OnInit, OnDestroy } from '@angular/core';
import { Store, select } from '@ngrx/store';
import { Subscription } from 'rxjs';

import { AppState } from 'src/app/core/store/app.state';
import { OrdersService } from 'src/app/core/services/orders/orders.service';
import { OrderModel } from '../../shared/models/Order';
import { OrderProduct } from '../../shared/models/OrderProduct';

@Component({
  selector: 'app-user-orders',
  templateUrl: './user-orders.component.html',
  styleUrls: ['./user-orders.component.scss']
})
export class UserOrdersComponent implements OnInit, OnDestroy {
  public notFoundMessage = 'You have not made any orders!';
  protected noOrders = false;
  public index = 0;
  private orders$: Subscription;
  public orders: OrderModel[];

  constructor(
    private store: Store<AppState>,
    private ordersService: OrdersService
  ) { }

  ngOnInit(): void {
    this.ordersService.getUserOrders();
    this.orders$ = this.store
      .pipe(select(state => state))
      .subscribe(state => {
          this.orders = state.orders.userOrders
            .sort((a: OrderModel, b: OrderModel) => +new Date(b.issuedOn) - +new Date(a.issuedOn));
      });
  }

  getTotalSum(orderedProducts: OrderProduct[]) {
    let total = 0;

    orderedProducts.forEach(product => {
      total += product.price * product.quantity;
    });

    return total.toFixed(2);
  }

  ngOnDestroy() {
    if (this.orders$) {
      this.orders$.unsubscribe();
    }
  }
}
