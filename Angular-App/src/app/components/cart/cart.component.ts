import { Component, OnInit, OnDestroy } from '@angular/core';
import { Subscription } from 'rxjs';
import { Store, select } from '@ngrx/store';
import { Router } from '@angular/router';

import { ProductInCartModel } from '../shared/models/ProductInTheCart';
import { AppState } from 'src/app/core/store/app.state';
import { RemoveFromCart, AddToCart, SyncCart } from 'src/app/core/store/cart/cart.actions';
import { OrdersService } from 'src/app/core/services/orders/orders.service';

@Component({
  selector: 'app-cart',
  templateUrl: './cart.component.html',
  styleUrls: ['./cart.component.scss']
})
export class CartComponent implements OnInit, OnDestroy {
  products: ProductInCartModel[];
  totalSum: number;
  products$: Subscription;
  subscriptions: any;

  constructor(
    private store: Store<AppState>,
    private orderService: OrdersService,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.products$ = this.store
      .pipe(select(state => state))
      .subscribe(state => {
        const products = state.products.all;
        const cartProductsIds = state.cart.products.map(product => product.id);
        const productsInCart = products.filter(product => cartProductsIds.includes(product.id));

        let total = 0;
        const allProducts: ProductInCartModel[] = [];

        for (const pr of productsInCart) {
          const product = new ProductInCartModel();

          product.id = pr.id;
          product.picture = pr.picture;
          product.name = pr.name;
          product.price = pr.price;
          product.quantity = state.cart.products.find(p => p.id === pr.id).quantity;
          total += product.quantity * product.price;
          
          allProducts.push(product);
        }

        this.products = allProducts;
        this.totalSum = total;
      });
  }

  increaseQuantity(pr: ProductInCartModel) {
    const quantity = pr.quantity;

    if (!isNaN(quantity) && quantity >= 1) {
      this.store.dispatch(new SyncCart(pr.id, quantity + 1));
    } else {
      this.store.dispatch(new SyncCart(pr.id, 1));
    }
  }

  decreaseQuantity(pr: ProductInCartModel) {
    const quantity = pr.quantity;

    if (!isNaN(quantity) && quantity > 1) {
      this.store.dispatch(new SyncCart(pr.id, quantity - 1));
    } else {
      this.store.dispatch(new SyncCart(pr.id, 1));
    }
  }

  deleteProduct(id: string) {
    this.store.dispatch(new RemoveFromCart(id));
  }

  checkOut() {
    const productList = [];

    for (const pr of this.products) {
      productList.push({
        id: pr.id,
        name: pr.name,
        quantity: pr.quantity,
        price: pr.price
      });
    }

    this.orderService.submitOrder(productList);
  }
  // checkOut() {
  //   // const productList = [];

  //   // for (const pr of this.products) {
  //   //   productList.push(new PaymentModel(
  //   //     pr.id,
  //   //     pr.name,
  //   //     pr.picture,
  //   //     pr.quantity,
  //   //     pr.price,
  //   //     this.totalSum
  //   //   ));
  //   // }
      
  //   // this.store.dispatch(new AddToPaymentPage(productList));
  //   // this.router.navigate(['/payment']);
  // }

  ngOnDestroy() {
    if (this.products$) {
      this.products$.unsubscribe();
    }
  }
}
