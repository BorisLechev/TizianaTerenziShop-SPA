import { Action } from '@ngrx/store';
import { ProductTypesModel } from 'src/app/components/shared/models/ProductTypes';

export const GET_ALL = '[PRODUCTTYPES] GET_ALL';

export class GetAllProductTypes implements Action {
  readonly type: string = GET_ALL;

  constructor (public payload: ProductTypesModel[]) { }
}