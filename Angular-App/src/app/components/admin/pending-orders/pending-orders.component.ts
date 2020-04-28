import { Component, OnInit, OnDestroy } from '@angular/core';
import { Subscription } from 'rxjs';
import { OrderModel } from '../../shared/models/Order';
import { Store, select } from '@ngrx/store';
import { AppState } from 'src/app/core/store/app.state';
import { OrdersService } from 'src/app/core/services/orders/orders.service';
import { OrderProduct } from '../../shared/models/OrderProduct';
import { AuthenticationService } from 'src/app/core/services/authentication/authentication.service';

@Component({
  selector: 'app-pending-orders',
  templateUrl: './pending-orders.component.html',
  styleUrls: ['./pending-orders.component.scss']
})
export class PendingOrdersComponent implements OnInit, OnDestroy {
  public notFoundMessage = 'You have not made any orders!';
  protected noOrders = false;
  public index = 0;
  private pendingOrders$: Subscription;
  public pendingOrders: OrderModel[];

  constructor(
    private store: Store<AppState>,
    private ordersService: OrdersService,
    private authService: AuthenticationService
  ) { }

  ngOnInit(): void {
    this.ordersService.getPendingOrders();
    this.pendingOrders$ = this.store
      .pipe(select(state => state))
      .subscribe(state => {
          this.pendingOrders = state.orders.pendingOrders
            .sort((a: OrderModel, b: OrderModel) => +new Date(b.issuedOn) - +new Date(a.issuedOn));
      });
  }

  approve(id: string) {
    if (this.authService.isAdmin()) {
      const order = this.pendingOrders.find(o => o.id === id);
      this.ordersService.approveOrder(id);
    }
  }

  getTotalSum(orderedProducts: OrderProduct[]) {
    let total = 0;

    orderedProducts.forEach(product => {
      total += product.price * product.quantity;
    });

    return total.toFixed(2);
  }

  ngOnDestroy() {
    if (this.pendingOrders$) {
      this.pendingOrders$.unsubscribe();
    }
  }
}
