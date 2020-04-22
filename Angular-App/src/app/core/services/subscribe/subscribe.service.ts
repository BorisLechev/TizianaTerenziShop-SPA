import { Injectable } from '@angular/core';
import { environment } from 'src/environments/environment';
import { HttpClient } from '@angular/common/http';
import { Store } from '@ngrx/store';
import { AppState } from '../../store/app.state';
import { ToastrService } from 'ngx-toastr';
import { SubscribeToNewslettersModel } from 'src/app/components/shared/models/SubscribeToNewsletters';
import { ResponseDataModel } from 'src/app/components/shared/models/ResponseDataModel';
import { SubscribeToNewsletters } from '../../store/subscribe/subscribe.actions';

@Injectable({
  providedIn: 'root'
})
export class SubscribeService {
  private readonly baseUrl = environment.apiBaseUrl;

  constructor(
    private http: HttpClient,
    private store: Store<AppState>,
    private toastr: ToastrService
  ) { }

  subscribeToNewsletters(subscribeToNewsletters: SubscribeToNewslettersModel) {
    this.http
      .post(this.baseUrl + 'subscribe/newsletters', subscribeToNewsletters)
      .subscribe((res: ResponseDataModel) => {
        const email: SubscribeToNewslettersModel = res.data;

        this.store.dispatch(new SubscribeToNewsletters(email));
        this.toastr.success(res.message);
      });
  }
}
