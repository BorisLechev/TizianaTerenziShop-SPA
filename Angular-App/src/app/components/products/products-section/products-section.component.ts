import { Component, OnInit, Input, OnDestroy } from '@angular/core';
import { Subscription } from 'rxjs';

import { ProductModel } from 'src/app/components/shared/models/Product';
import { ProductsService } from 'src/app/core/services/products/products.service';
import { Store, select } from '@ngrx/store';
import { AppState } from 'src/app/core/store/app.state';

@Component({
  selector: 'app-products-section',
  templateUrl: './products-section.component.html',
  styleUrls: ['./products-section.component.scss']
})
export class ProductsSectionComponent implements OnInit, OnDestroy {
  public productsToView: ProductModel[];
  public products: ProductModel[];
  private products$: Subscription;

  constructor(
    private productService: ProductsService,
    private store: Store<AppState>
  ) { }

  ngOnInit(): void {
    this.productService.getAllProducts();
    
    this.products$ = this.store
      .pipe(select(state => state.products.all))
      .subscribe(products => {
        this.products = products;
      });
  }

  ngOnDestroy() {
    if (this.products$) {
      this.products$.unsubscribe();
    }
  }
}
