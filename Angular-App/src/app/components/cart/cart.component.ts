import { Component, OnInit } from '@angular/core';
import { Subscription } from 'rxjs';
import { Store, select } from '@ngrx/store';

import { ProductInCartModel } from '../shared/models/ProductInTheCart';
import { AppState } from 'src/app/core/store/app.state';
import { BaseComponent } from '../base.component';
import { RemoveFromCart } from 'src/app/core/store/cart/cart.actions';
import { OrdersService } from 'src/app/core/services/orders/orders.service';

@Component({
  selector: 'app-cart',
  templateUrl: './cart.component.html',
  styleUrls: ['./cart.component.scss']
})
export class CartComponent implements OnInit {
  products: ProductInCartModel[];
  totalSum: number;
  products$: Subscription;
  subscriptions: any;

  constructor(
    private store: Store<AppState>,
    private orderService: OrdersService
    ) { }

  ngOnInit(): void {
    this.products$ = this.store.pipe(select(state => state))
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

    // this.subscriptions.push(this.products$);
      }

      increaseQuantity(pr: ProductInCartModel) {
        pr.quantity += 1;
      }

      decreaseQuantity(pr: ProductInCartModel) {
        if (pr.quantity > 1) {
          pr.quantity -= 1;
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
  }
