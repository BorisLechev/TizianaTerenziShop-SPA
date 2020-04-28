import { Component, OnInit } from '@angular/core';
import { NotesService } from 'src/app/core/services/notes/notes.service';
import { FormBuilder, Validators } from '@angular/forms';
import { NoteModel } from 'src/app/components/shared/models/Note';
import { AuthenticationService } from 'src/app/core/services/authentication/authentication.service';

@Component({
  selector: 'app-create-note',
  templateUrl: './create-note.component.html',
  styleUrls: ['./create-note.component.scss']
})
export class CreateNoteComponent implements OnInit {
  createNoteForm;

  constructor(
    private authService: AuthenticationService,
    private notesService: NotesService,
    private fb: FormBuilder
  ) { }

  ngOnInit(): void {
    this.createNoteForm = this.fb.group({ // group група от много полета form отива в <form> html
      // какво има в полето и валидатори required, че е зад. полето във втори масив, защото иначе 3-я аргумент е асинхронен валидатор
      name: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(20)]], // отива в formControlName на input fullName
    });
  }

  get f() {
    return this.createNoteForm.controls;
  }

  get invalid() {
    return this.createNoteForm.invalid;
  }

  createNote() {
    if (this.createNoteForm.invalid || !this.authService.isAdmin()) {
      return;
    }

    const note: NoteModel = Object.assign({}, this.createNoteForm.value);

    this.notesService.createNote(note);
  }
}
