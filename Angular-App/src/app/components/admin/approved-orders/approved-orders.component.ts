import { Component, OnInit, OnDestroy } from '@angular/core';
import { Subscription } from 'rxjs';
import { OrderModel } from '../../shared/models/Order';
import { Store, select } from '@ngrx/store';
import { AppState } from 'src/app/core/store/app.state';
import { OrdersService } from 'src/app/core/services/orders/orders.service';
import { OrderProduct } from '../../shared/models/OrderProduct';

@Component({
  selector: 'app-approved-orders',
  templateUrl: './approved-orders.component.html',
  styleUrls: ['./approved-orders.component.scss']
})
export class ApprovedOrdersComponent implements OnInit, OnDestroy {
  public notFoundMessage = 'You have not made any orders!';
  protected noOrders = false;
  public index = 0;
  private approvedOrders$: Subscription;
  public approvedOrders: OrderModel[];

  constructor(
    private store: Store<AppState>,
    private ordersService: OrdersService
  ) { }

  ngOnInit(): void {
    this.ordersService.getApprovedOrders();
    this.approvedOrders$ = this.store
      .pipe(select(state => state))
      .subscribe(state => {
          this.approvedOrders = state.orders.approvedOrders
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
    if (this.approvedOrders$) {
      this.approvedOrders$.unsubscribe();
    }
  }
}
