import { Action } from '@ngrx/store';
import { OrderModel } from 'src/app/components/shared/models/Order';

export const SUBMIT_ORDER = '[ORDERS] SUBMIT_ORDER';

export class SubmitOrder implements Action {
    readonly type: string = SUBMIT_ORDER;
  
    constructor (public payload: OrderModel) { }
}