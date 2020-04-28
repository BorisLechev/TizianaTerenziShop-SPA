import { Component, OnInit, OnDestroy } from '@angular/core';
import { Subscription } from 'rxjs';
import { Store, select } from '@ngrx/store';
import { Router } from '@angular/router';
import { FormBuilder, Validators } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';

import { ProductInCartModel } from '../shared/models/ProductInTheCart';
import { AppState } from 'src/app/core/store/app.state';
import { RemoveFromCart, AddToCart, SyncCart } from 'src/app/core/store/cart/cart.actions';
import { OrdersService } from 'src/app/core/services/orders/orders.service';
import { DiscountCodeModel } from '../shared/models/DiscountCode';
import { DiscountCodesService } from 'src/app/core/services/discountCodes/discount-codes.service';
import { AuthenticationService } from 'src/app/core/services/authentication/authentication.service';

@Component({
  selector: 'app-cart',
  templateUrl: './cart.component.html',
  styleUrls: ['./cart.component.scss']
})
export class CartComponent implements OnInit, OnDestroy {
  // applyDiscountCodeForm;
  products: ProductInCartModel[];
  totalSum: number;
  private products$: Subscription;
  // public discountCode: DiscountCodeModel;
  // public discountCodeName: string;
  // public discount = null;
  // public discountCodes: DiscountCodeModel[];

  constructor(
    private authService: AuthenticationService,
    private store: Store<AppState>,
    private fb: FormBuilder,
    private orderService: OrdersService,
    // private discountCodesService: DiscountCodesService,
    private router: Router,
    private toastrService: ToastrService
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

    // this.discountCodesService.getAllDiscountCodes();

    // this.store
    //   .pipe(select(state => state.discountCodes.appliedCode))
    //   .subscribe(discountCodes => {
    //     this.discountCode = discountCodes[0];
    //     this.discount = this.discountCode.discount;
    //     console.log(this.discountCode);
    //   });

    // this.applyDiscountCodeForm = this.fb.group({ // group група от много полета form отива в <form> html
    //   // какво има в полето и валидатори required, че е зад. полето във втори масив, защото иначе 3-я аргумент е асинхронен валидатор
    //   name: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(30)]]
    // });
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

  // applyDiscountCode() {
  //   if (this.applyDiscountCodeForm.invalid) {
  //     return;
  //   }

  //   const discountCode = this.applyDiscountCodeForm.value;
  //   this.applyDiscountCodeForm.reset();

  //   document.getElementById('discount-tag-container').style.display = 'block';

  //   this.store.dispatch(new ApplyDiscountCode(discountCode));
  // }

  // deleteDiscountCode(id: string) {
  //   document.getElementById('discount-tag-container').style.display = 'none';
  //   this.discount = null;
  //   this.store.dispatch(new DeleteDiscountCode(id));
  // }

  // totalPrice() {
  //   if (this.discount !== null) {
  //     return this.totalSum - (this.totalSum * this.discount) / 100;
  //   }

  //   return this.totalSum;
  // }

  checkOut() {
    if (!this.authService.isAuthenticated()) {
      this.toastrService.warning('Please, login.');
      return;
    }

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

  // get f() {
  //   return this.applyDiscountCodeForm.controls;
  // }

  // get invalid() {
  //   return this.applyDiscountCodeForm.invalid;
  // }

  ngOnDestroy() {
    if (this.products$) {
      this.products$.unsubscribe();
    }
  }
}
