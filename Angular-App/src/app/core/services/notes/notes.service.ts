import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Store } from '@ngrx/store';
import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';

import { AppState } from '../../store/app.state';
import { NoteModel } from 'src/app/components/shared/models/Note';
import { GetAllNotes, CreateNote } from '../../store/Notes/notes.actions';
import { ResponseDataModel } from 'src/app/components/shared/models/ResponseDataModel';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class NotesService {
  private readonly baseUrl = environment.apiBaseUrl;

  constructor(
    private http: HttpClient,
    private router: Router,
    private store: Store<AppState>,
    private toastr: ToastrService
  ) { }

  getAllNotes() {
    this.http.get<NoteModel[]>(this.baseUrl + 'notes/getAll')
      .subscribe(notes => {
        this.store.dispatch(new GetAllNotes(notes));
      });
  }

  createNote(noteModel: NoteModel) {
    this.http
      .post(this.baseUrl + 'admin/notes/create', noteModel)
      .subscribe((res: ResponseDataModel) => {
        const note: NoteModel = res.data;

        this.store.dispatch(new CreateNote(note));
        this.router.navigate(['/home']);
        this.toastr.success(res.message);
      });
  }
}
