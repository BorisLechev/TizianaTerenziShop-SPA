import { Action } from '@ngrx/store';
import { ProductModel } from 'src/app/components/shared/models/Product';

export const GET_ALL = '[PRODUCTS] GET_ALL';
export const CREATE_PRODUCT = '[PRODUCTS] CREATE';

export class GetAllProducts implements Action {
  readonly type: string = GET_ALL;

  constructor (public payload: ProductModel[]) { }
}

export class CreateProduct implements Action {
  readonly type: string = CREATE_PRODUCT;

  constructor (public payload: ProductModel) { }
}
