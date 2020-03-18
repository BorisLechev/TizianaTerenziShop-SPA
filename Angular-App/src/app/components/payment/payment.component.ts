import { Component, OnInit } from '@angular/core';
import { Subscription } from 'rxjs';
import { Store, select } from '@ngrx/store';
import { AppState } from 'src/app/core/store/app.state';
import { ProductInCartModel } from '../shared/models/ProductInTheCart';

@Component({
  selector: 'app-payment',
  templateUrl: './payment.component.html',
  styleUrls: ['./payment.component.scss']
})
export class PaymentComponent implements OnInit {
  products: ProductInCartModel[];
  totalSum: number;
  products$: Subscription;
  
  constructor(
    private store: Store<AppState>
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
}
