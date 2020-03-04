import { Action } from '@ngrx/store';
import { FragranceGroupModel } from 'src/app/components/shared/models/FragranceGroupModel';

export const GET_ALL = '[FRAGRANCEGROUPES] GET_ALL';

export class GetAllFragranceGroups implements Action {
  readonly type: string = GET_ALL;

  constructor (public payload: FragranceGroupModel[]) { }
}