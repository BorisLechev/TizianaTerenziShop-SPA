import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Store } from '@ngrx/store';
import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';

import { ProductModel } from 'src/app/components/shared/models/Product';
import { CreateProductModel } from 'src/app/components/shared/models/CreateProductModel';
import { AppState } from '../../store/app.state';
import { GetRequestBegin, GetRequestEnd } from '../../store/http/http.actions';
import { GetAllProducts, EditProduct, DeleteProduct } from '../../store/products/products.actions';
import { ResponseDataModel } from 'src/app/components/shared/models/ResponseDataModel';
import { ProductTypesModel } from 'src/app/components/shared/models/ProductTypes';
import { GetAllProductTypes } from '../../store/productTypes/productTypes.actions';
import { NoteModel } from 'src/app/components/shared/models/Note';
import { GetAllNotes } from '../../store/Notes/notes.actions';
import { EditProductModel } from 'src/app/components/shared/models/EditProduct';
import { FragranceGroupModel } from 'src/app/components/shared/models/FragranceGroupModel';
import { GetAllFragranceGroups } from '../../store/fragranceGroups/fragranceGroups.actions';
import { environment } from 'src/environments/environment';

const fiveMinutes = 1000 * 60;

@Injectable({
  providedIn: 'root'
})
export class ProductService {
  private readonly baseUrl = environment.apiBaseUrl;
  private productsCached: boolean = false;
  private cacheTime: number;

  constructor(
    private http: HttpClient,
    private store: Store<AppState>,
    private router: Router,
    private toastr: ToastrService
  ) { }

  getAllProducts() {
    if (this.productsCached && (new Date().getTime() - this.cacheTime) < fiveMinutes) {
      return;
    }

    this.productsCached = true;
    this.cacheTime = new Date().getTime();

    this.store.dispatch(new GetRequestBegin());

    return this.http
      .get<ProductModel[]>(this.baseUrl + 'products/all')
      .subscribe(products => {
        products.forEach(p => p.reviews = []);

        this.store.dispatch(new GetAllProducts(products));
        this.store.dispatch(new GetRequestEnd());
      });
  }

  createProduct(createProductModel: CreateProductModel) {
    this.http
      .post(this.baseUrl + 'admin/products/create', createProductModel)
      .subscribe((res: ResponseDataModel) => {
        this.router.navigate([this.baseUrl + 'all']);
        this.toastr.success(res.message);
      });
  }

  editProduct(editProductModel: EditProductModel, productId: string) {
    this.http
    .put(this.baseUrl + `admin/products/edit/${productId}`, editProductModel)
    .subscribe((res: ResponseDataModel) => {
      const product: EditProductModel = res.data;
      // product.reviews = [];

      this.store.dispatch(new EditProduct(product));
      this.router.navigate([this.baseUrl + 'products/all']);
      this.toastr.success(res.message);
    });
  }

  deleteProduct(productId: string, activeModal) {
    this.http
      .delete(this.baseUrl + `admin/products/delete/${productId}`)
      .subscribe((res: ResponseDataModel) => {
        this.store.dispatch(new DeleteProduct(productId));
        activeModal.close();
        this.toastr.success(res.message);
      });
  }

  getAllProductTypes() {
    this.http
    .get<ProductTypesModel[]>(this.baseUrl + 'productTypes/all')
    .subscribe(productTypes => {
      this.store.dispatch(new GetAllProductTypes(productTypes));
    });
  }

  getAllFragranceGroups() {
    this.http
      .get<FragranceGroupModel[]>(this.baseUrl + 'fragranceGroups/all')
      .subscribe(fragranceGroups => {
        this.store.dispatch(new GetAllFragranceGroups(fragranceGroups));
      });
  }

  getAllNotes() {
    this.http
    .get<NoteModel[]>(this.baseUrl + 'notes/all')
    .subscribe(notes => {
      this.store.dispatch(new GetAllNotes(notes));
    });
  }
}
