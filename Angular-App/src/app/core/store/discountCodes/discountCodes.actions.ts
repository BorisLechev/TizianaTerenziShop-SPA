import { Action } from '@ngrx/store';
import { DiscountCodeModel } from 'src/app/components/shared/models/DiscountCode';

export const GET_ALL = '[DISCOUNTCODES] GET_ALL';
export const ADD_DISCOUNT_CODE = '[DISCOUNTCODES] ADD_DISCOUNT_CODE';
export const DELETE_DISCOUNT_CODE = '[DISCOUNTCODES] DELETE';
// export const APPLY_DISCOUNT_CODE = '[DISCOUNTCODES] APPLY_DISCOUNT_CODE';

export class GetAllDiscountCodes implements Action {
  readonly type: string = GET_ALL;

  constructor (public payload: DiscountCodeModel[]) { }
}

export class CreateDiscountCode implements Action {
  readonly type: string = ADD_DISCOUNT_CODE;

  constructor (public payload: DiscountCodeModel) { }
}

export class DeleteDiscountCode implements Action {
  readonly type: string = DELETE_DISCOUNT_CODE;

  constructor (public discountCodeId: string) { }
}

// export class ApplyDiscountCode implements Action {
//   readonly type: string = APPLY_DISCOUNT_CODE;

//   constructor (public payload: DiscountCodeModel) { }
// }