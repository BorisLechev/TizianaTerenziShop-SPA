import { Action } from '@ngrx/store';
import { NoteModel } from 'src/app/components/shared/models/Note';

export const GET_ALL = '[NOTES] GET_ALL';

export class GetAllNotes implements Action {
  readonly type: string = GET_ALL;

  constructor (public payload: NoteModel[]) { }
}