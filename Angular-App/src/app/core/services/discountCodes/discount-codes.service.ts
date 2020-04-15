import { Injectable } from '@angular/core';
import { environment } from 'src/environments/environment';
import { HttpClient } from '@angular/common/http';
import { Store } from '@ngrx/store';
import { AppState } from '../../store/app.state';
import { ToastrService } from 'ngx-toastr';
import { DiscountCodeModel } from 'src/app/components/shared/models/DiscountCode';
import { GetAllDiscountCodes, CreateDiscountCode, DeleteDiscountCode } from '../../store/discountCodes/discountCodes.actions';
import { ResponseDataModel } from 'src/app/components/shared/models/ResponseDataModel';

@Injectable({
  providedIn: 'root'
})
export class DiscountCodesService {
  private readonly baseUrl = environment.apiBaseUrl;

  constructor(
    private http: HttpClient,
    private store: Store<AppState>,
    private toastr: ToastrService
  ) { }

  getAllDiscountCodes() {
    this.http
    .get<DiscountCodeModel[]>(this.baseUrl + 'admin/discountCodes/all')
    .subscribe(discountCodes => {
      this.store.dispatch(new GetAllDiscountCodes(discountCodes));
    });
  }

  createDiscountCode(discountCodeModel: DiscountCodeModel) {
    this.http
      .post(this.baseUrl + 'admin/discountCodes/create', discountCodeModel)
      .subscribe((res: ResponseDataModel) => {
        const discountCode: DiscountCodeModel = res.data;

        this.store.dispatch(new CreateDiscountCode(discountCode));
        this.toastr.success(res.message);
      });
  }

  deleteDiscountCode(discountCodeId: string, activeModal) {
    this.http
      .delete(this.baseUrl + `admin/discountCodes/delete/${discountCodeId}`)
      .subscribe((res: ResponseDataModel) => {
        this.store.dispatch(new DeleteDiscountCode(discountCodeId));
        activeModal.close();
        this.toastr.success(res.message);
      });
  }
}
