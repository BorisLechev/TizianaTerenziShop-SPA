import { Component, Input } from '@angular/core';
import { ProductModel } from 'src/app/components/shared/models/Product';
import { Router } from '@angular/router';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';

import { AuthenticationService } from 'src/app/core/services/authentication/authentication.service';
import { CartProductModel } from 'src/app/components/shared/models/CartProduct';
import { Store } from '@ngrx/store';
import { AppState } from 'src/app/core/store/app.state';
import { AddToCart } from 'src/app/core/store/cart/cart.actions';
import { DeleteProductModalComponent } from '../delete-product-modal/delete-product-modal.component';

@Component({
  selector: 'app-product-card',
  templateUrl: './product-card.component.html',
  styleUrls: ['./product-card.component.scss']
})
export class ProductCardComponent {
  @Input('product')
  product: ProductModel;

  constructor(
    public authService: AuthenticationService,
    private store: Store<AppState>,
    private router: Router,
    private modalService: NgbModal
  ) { }

  productDetails() {
    // if (this.authService.isAuthenticated()) {
      this.router.navigate([`/user/fragrance/details/${this.product.id}`]);
    // }
  }

  addToCart() {
    const productToAdd = new CartProductModel (
      this.product.id,
      this.product.name,
      1,
      this.product.price
    );
      
    this.store.dispatch(new AddToCart(productToAdd));
    this.router.navigate(['/cart']);
  }

  editProduct() {
    this.router.navigate([`/admin/product/edit/${this.product.id}`]);
  }

  deleteProduct() {
    const deleteRef = this.modalService.open(DeleteProductModalComponent);

    deleteRef.componentInstance.productId = this.product.id;
    deleteRef.result
      .then((result) => {
      })
      .catch((error) => {
      });
  }
}
