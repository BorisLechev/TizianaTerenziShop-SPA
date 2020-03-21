import { Component, OnInit, OnDestroy } from '@angular/core';
import { Store, select } from '@ngrx/store';
import { ActivatedRoute } from '@angular/router';
import { Subscription } from 'rxjs';

import { AuthenticationService } from 'src/app/core/services/authentication/authentication.service';
import { AppState } from 'src/app/core/store/app.state';
import { OrderModel } from '../../shared/models/Order';

@Component({
  selector: 'app-order-details',
  templateUrl: './order-details.component.html',
  styleUrls: ['./order-details.component.scss']
})
export class OrderDetailsComponent implements OnInit, OnDestroy {
  public notFoundMessage = 'ORDER NOT FOUND';
  private orderId: string;
  private orders$: Subscription;
  public order: OrderModel;

  constructor(
    protected authService: AuthenticationService,
    private store: Store<AppState>,
    private route: ActivatedRoute
  ) { }

  ngOnInit(): void {
    this.orderId = this.route.snapshot.params['id'];

    this.orders$ = this.store
      .pipe(select(state => state.orders))
      .subscribe(orders => {
        if (orders.userOrders.length > 0) {
          this.order = orders.userOrders.find(o => o.id === this.orderId);
        }
      });
  }

  toLocaleString(date) {
    return new Date(date).toLocaleString();
  }

  getTotalSum(products) {
    let total = 0;
    for (const pr of products) {
      total += pr.price * pr.quantity;
    }

    total.toFixed(2);

    return total;
  }

  ngOnDestroy() {
    if (this.orders$) {
      this.orders$.unsubscribe();
    }
  }

}
