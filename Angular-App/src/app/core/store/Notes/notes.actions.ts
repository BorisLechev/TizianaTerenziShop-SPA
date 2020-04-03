import { Action } from '@ngrx/store';
import { NoteModel } from 'src/app/components/shared/models/Note';

export const GET_ALL = '[NOTES] GET_ALL';
export const ADD_NOTE = '[NOTES] ADD_NOTE';

export class GetAllNotes implements Action {
  readonly type: string = GET_ALL;

  constructor (public payload: NoteModel[]) { }
}

export class CreateNote implements Action {
  readonly type: string = ADD_NOTE;

  constructor (public payload: NoteModel) { }
}