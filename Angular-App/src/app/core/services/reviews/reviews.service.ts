import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Review } from 'src/app/components/shared/models/Review';
import { AppState } from '../../store/app.state';
import { Store } from '@ngrx/store';
import { ToastrService } from 'ngx-toastr';

import { GetProductReviews, AddProductReview, DeleteProductReview } from '../../store/products/products.actions';
import { ResponseDataModel } from 'src/app/components/shared/models/ResponseDataModel';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class ReviewsService {
  private readonly baseUrl = `${environment.apiBaseUrl}reviews/`;

  constructor(
    private http: HttpClient,
    private store: Store<AppState>,
    private toastr: ToastrService
  ) { }

  createReview(data: object, id: string) {
    this.http
      .post(this.baseUrl + `create/${id}`, data)
      .subscribe((res: ResponseDataModel) => {
        this.store.dispatch(new AddProductReview(res.data, id));
        this.toastr.success(res.message);
      });
  }

  getAllProductReviews(productId: string) {
    return this.http
    .get<Review[]>(this.baseUrl + `all/${productId}`)
    .subscribe(reviews => {
      this.store.dispatch(new GetProductReviews(reviews, productId));
    });
  }

  deleteReview(reviewId: string, productId: string, activeModal) {
    this.http
      .delete(this.baseUrl + `delete/${reviewId}`)
      .subscribe((res: ResponseDataModel) => {
        this.store.dispatch(new DeleteProductReview(reviewId, productId));
        activeModal.close();
        this.toastr.success(res.message);
      });
  }
}
