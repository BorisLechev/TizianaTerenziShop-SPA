import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Store } from '@ngrx/store';

import { ProductModel } from 'src/app/components/shared/models/Product';
import { AppState } from '../../store/app.state';
import { GetRequestBegin, GetRequestEnd } from '../../store/http/http.actions';
import { GetAllProducts } from '../../store/products/products.actions';

@Injectable({
  providedIn: 'root'
})
export class ProductService {
  private readonly baseUrl = 'https://localhost:44301/api/products/';

  constructor(
    private http: HttpClient,
    private store: Store<AppState>) { }

  getAllProducts() {
    this.store.dispatch(new GetRequestBegin());

    return this.http.get<ProductModel[]>(this.baseUrl + 'all')
      .subscribe(products => {
        this.store.dispatch(new GetAllProducts(products));
        this.store.dispatch(new GetRequestEnd());
      });
  }
}
