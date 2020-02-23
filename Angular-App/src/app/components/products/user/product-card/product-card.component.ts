import { Component, Input } from '@angular/core';
import Product from 'src/app/components/shared/models/Product';
import { Router } from '@angular/router';

import { AuthService } from 'src/app/core/services/auth/auth.service';

@Component({
  selector: 'app-product-card',
  templateUrl: './product-card.component.html',
  styleUrls: ['./product-card.component.scss']
})
export class ProductCardComponent {
  @Input('product')
  product: Product;

  constructor(public authService: AuthService, private router: Router) { }

  productDetails() {
    // if (this.authService.isAuthenticated()) {
      this.router.navigate([`/user/fragrance/details/${this.product.id}`]);
    // }
  }
}
