import { Action } from '@ngrx/store';
import { SubscribeToNewslettersModel } from 'src/app/components/shared/models/SubscribeToNewsletters';

export const SUBSCRIBE_TO_NEWSLETTERS = '[SUBSCRIBE] SUBSCRIBE_TO_NEWSLETTERS';

export class SubscribeToNewsletters implements Action {
  readonly type: string = SUBSCRIBE_TO_NEWSLETTERS;

  constructor (public payload: SubscribeToNewslettersModel) { }
}