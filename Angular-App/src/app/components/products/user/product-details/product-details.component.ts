import { Component, OnInit, OnDestroy } from '@angular/core';
import { Subscription } from 'rxjs';
import { ActivatedRoute, Router } from '@angular/router';
import { Store, select } from '@ngrx/store';

import { ProductService } from 'src/app/core/services/product/product.service';
import { ProductModel } from 'src/app/components/shared/models/Product';
import { OrdersService } from 'src/app/core/services/orders/orders.service';
import { AppState } from 'src/app/core/store/app.state';
import { CartProductModel } from 'src/app/components/shared/models/CartProduct';
import { AddToCart } from 'src/app/core/store/cart/cart.actions';

@Component({
  selector: 'app-product-details',
  templateUrl: './product-details.component.html',
  styleUrls: ['./product-details.component.scss']
})
export class ProductDetailsComponent implements OnInit, OnDestroy {
  private productId: string;
  private products$: Subscription;
  public product: ProductModel;
  public quantity = 1;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private productService: ProductService,
    private orderService: OrdersService,
    private store: Store<AppState>
  ) { }

  ngOnInit(): void {
    this.productId = this.route.snapshot.params['id'];

    this.productService.getAllProducts();
    this.products$ = this.store
      .pipe(select(state => state.products.all))
      .subscribe(products => {
        this.product = products.find(product => product.id === this.productId);
      });
  }

  addToCart() {
    const productToAdd = new CartProductModel (
      this.product.id,
      this.product.name,
      this.quantity,
      this.product.price
      );
      
    this.store.dispatch(new AddToCart(productToAdd));
    this.router.navigate(['/cart']);
  }

  increaseQuantity() {
    this.quantity += 1;
  }

  decreaseQuantity() {
    if (this.quantity > 1) {
      this.quantity -= 1;
    }
  }

  ngOnDestroy() {
    if (this.products$) {
      this.products$.unsubscribe();
    }
  }
}
