import { NoteModel } from 'src/app/components/shared/models/Note';

export interface NotesState {
    readonly all: NoteModel[];
}