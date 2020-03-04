import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Store } from '@ngrx/store';

import { AppState } from '../../store/app.state';
import { FragranceGroupModel } from 'src/app/components/shared/models/FragranceGroupModel';
import { GetAllFragranceGroups } from '../../store/fragranceGroups/fragranceGroups.actions';

@Injectable({
  providedIn: 'root'
})
export class FragranceGroupsService {
  private readonly baseUrl = 'https://localhost:44301/api/productGroups/';

  constructor(
    private http: HttpClient,
    private store: Store<AppState>
  ) { }

  getAllFragranceGroups() {
    this.http
      .get<FragranceGroupModel[]>(this.baseUrl + 'getAll')
      .subscribe(fragranceGroups => {
        this.store.dispatch(new GetAllFragranceGroups(fragranceGroups));
      });
  }
}
