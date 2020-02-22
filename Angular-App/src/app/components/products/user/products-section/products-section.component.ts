import { Component, OnInit, OnDestroy } from '@angular/core';
import { Subscription } from 'rxjs';

import ProductCard from 'src/app/components/shared/models/ProductCard';
import { ProductService } from 'src/app/core/services/product/product.service';

@Component({
  selector: 'app-products-section',
  templateUrl: './products-section.component.html',
  styleUrls: ['./products-section.component.scss']
})
export class ProductsSectionComponent implements OnInit, OnDestroy {
  public productsToView: ProductCard[];
  private products: ProductCard[];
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
