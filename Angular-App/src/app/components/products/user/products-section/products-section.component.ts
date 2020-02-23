import { Component, OnInit, OnDestroy } from '@angular/core';
import { Subscription } from 'rxjs';

import Product from 'src/app/components/shared/models/Product';
import { ProductService } from 'src/app/core/services/product/product.service';

@Component({
  selector: 'app-products-section',
  templateUrl: './products-section.component.html',
  styleUrls: ['./products-section.component.scss']
})
export class ProductsSectionComponent implements OnInit, OnDestroy {
  public productsToView: Product[];
  private products: Product[];
  private products$: Subscription;

  constructor(private productService: ProductService) { }

  ngOnInit() {
    this.products$ = this.productService
      .getAllProducts()
      .subscribe((data) => {
        this.productsToView = data;
      });
  }

  ngOnDestroy() {
    this.products$.unsubscribe();
  }
}
