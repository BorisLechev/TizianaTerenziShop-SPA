import { Component, OnInit, OnDestroy } from '@angular/core';
import { Subscription, Observable } from 'rxjs';
import { ActivatedRoute, Router } from '@angular/router';
import { Store, select } from '@ngrx/store';

import { ProductService } from 'src/app/core/services/product/product.service';
import { ProductModel } from 'src/app/components/shared/models/Product';
import { OrdersService } from 'src/app/core/services/orders/orders.service';
import { AppState } from 'src/app/core/store/app.state';
import { CartProductModel } from 'src/app/components/shared/models/CartProduct';
import { AddToCart } from 'src/app/core/store/cart/cart.actions';
import { ReviewService } from 'src/app/core/services/review/review.service';
import { Review } from 'src/app/components/shared/models/Review';

@Component({
  selector: 'app-product-details',
  templateUrl: './product-details.component.html',
  styleUrls: ['./product-details.component.scss']
})
export class ProductDetailsComponent implements OnInit, OnDestroy {
  public notFoundMessage = 'PRODUCT NOT FOUND';
  public productId: string;
  private products$: Subscription;
  // public reviews$: Observable<Review[]>;
  public reviews$: Subscription;
  public review$: Subscription;
  public product: ProductModel;
  public quantity = 1;
  public reviews: Review[];

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private productService: ProductService,
    private orderService: OrdersService,
    private reviewsService: ReviewService,
    private store: Store<AppState>
  ) { }

  ngOnInit(): void {
    this.productId = this.route.snapshot.params['id'];

    this.reviewsService.getAllProductReviews(this.productId);
    // this.reviews$ = this.reviewsService.getAllProductReviews(this.productId);

    this.productService.getAllProducts();
    this.products$ = this.store
      .pipe(select(state => state.products.all))
      .subscribe(products => {
        this.product = products.find(product => product.id === this.productId);
        // this.reviews = this.product.reviews;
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

  // submitReview(body: Object) {
  //   this.review$ = this.reviewService
  //     .createReview(body, this.productId)
  //     .subscribe((data) => {
  //       this.loadReviews();
  //     });
  // }

  loadReviews() {
    // this.reviews$ = this.reviewService.getAllProductReviews(this.productId);
  }

  ngOnDestroy() {
    if (this.products$) {
      this.products$.unsubscribe();
    }

    if (this.review$) {
      this.review$.unsubscribe();
    }
  }
}
