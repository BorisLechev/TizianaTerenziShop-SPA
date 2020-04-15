import { NotesState } from './notes.state';
import { GET_ALL, ADD_NOTE } from './notes.actions';
import { NoteModel } from 'src/app/components/shared/models/Note';

const initialState: NotesState = {
    all: []
};

function addNote(state: NotesState, note: NoteModel) {
  return Object.assign({}, state, {
    all: [...state.all, note]
  });
}
  
function getAllNotes(state: NotesState, notes: NoteModel[]) {
    return Object.assign({}, state, {
      all: notes
    });
}
  
export function notesReducer (state: NotesState = initialState, action) {
    switch (action.type) {
      case GET_ALL:
        return getAllNotes(state, action.payload);
      case ADD_NOTE:
        return addNote(state, action.payload);
      default:
        return state;
    }
}