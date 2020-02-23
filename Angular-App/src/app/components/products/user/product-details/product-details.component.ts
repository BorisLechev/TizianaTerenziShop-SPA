import { Component, OnInit, OnDestroy } from '@angular/core';
import { Subscription } from 'rxjs';
import { ActivatedRoute, Router } from '@angular/router';

import { ProductService } from 'src/app/core/services/product/product.service';
import Product from 'src/app/components/shared/models/Product';

@Component({
  selector: 'app-product-details',
  templateUrl: './product-details.component.html',
  styleUrls: ['./product-details.component.scss']
})
export class ProductDetailsComponent implements OnInit, OnDestroy {
  private productId: string;
  private products$: Subscription;
  public product: Product;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private productService: ProductService,
  ) { }

  ngOnInit(): void {
    this.productId = this.route.snapshot.params['id'];

    this.products$ = this.productService
      .getAllProducts()
      .subscribe((data) => {
        this.product = data.find(product => product.id === this.productId);
      });
  }

  ngOnDestroy() {
    if (this.products$) {
      this.products$.unsubscribe();
    }
  }
}
