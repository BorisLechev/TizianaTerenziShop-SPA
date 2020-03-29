import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Store } from '@ngrx/store';

import { AppState } from '../../store/app.state';
import { NoteModel } from 'src/app/components/shared/models/Note';
import { GetAllNotes } from '../../store/Notes/notes.actions';

@Injectable({
  providedIn: 'root'
})
export class NotesService {
  private readonly baseUrl = 'https://localhost:44301/api/notes/';

  constructor(
    private http: HttpClient,
    private store: Store<AppState>
  ) { }

  getAllNotes() {
    this.http.get<NoteModel[]>(this.baseUrl + 'getAll')
      .subscribe(notes => {
        this.store.dispatch(new GetAllNotes(notes));
      });
  }
}
