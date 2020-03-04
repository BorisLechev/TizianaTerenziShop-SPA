import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Store } from '@ngrx/store';
import { Router } from '@angular/router';

import { ProductModel } from 'src/app/components/shared/models/Product';
import { CreateProductModel } from 'src/app/components/shared/models/CreateProductModel';
import { AppState } from '../../store/app.state';
import { GetRequestBegin, GetRequestEnd } from '../../store/http/http.actions';
import { GetAllProducts } from '../../store/products/products.actions';
import { ResponseDataModel } from 'src/app/components/shared/models/ResponseDataModel';
import { ProductTypesModel } from 'src/app/components/shared/models/ProductTypes';
import { GetAllProductTypes } from '../../store/productTypes/productTypes.actions';
import { NoteModel } from 'src/app/components/shared/models/Note';
import { GetAllNotes } from '../../store/Notes/notes.actions';

@Injectable({
  providedIn: 'root'
})
export class ProductService {
  private readonly baseUrl = 'https://localhost:44301/api/';

  constructor(
    private http: HttpClient,
    private store: Store<AppState>,
    private router: Router) { }

  getAllProducts() {
    this.store.dispatch(new GetRequestBegin());

    return this.http.get<ProductModel[]>(this.baseUrl + 'products/all')
      .subscribe(products => {
        this.store.dispatch(new GetAllProducts(products));
        this.store.dispatch(new GetRequestEnd());
      });
  }

  createProduct(createProductModel: CreateProductModel) {
    this.http
      .post(this.baseUrl + 'admin/products', createProductModel)
      .subscribe((res: ResponseDataModel) => {
        this.router.navigate([this.baseUrl + 'all']);
      });
  }

  getAllProductTypes() {
    this.http
    .get<ProductTypesModel[]>(this.baseUrl + 'productTypes/getAll')
    .subscribe(productTypes => {
      this.store.dispatch(new GetAllProductTypes(productTypes));
    });
  }

  getAllNotes() {
    this.http
    .get<NoteModel[]>(this.baseUrl + 'notes/getAll')
    .subscribe(notes => {
      this.store.dispatch(new GetAllNotes(notes));
    });
  }
}
