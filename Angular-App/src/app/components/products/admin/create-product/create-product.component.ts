import { Component, OnInit, OnDestroy } from '@angular/core';
import { FormBuilder, Validators, FormArray } from '@angular/forms';
import { Router } from '@angular/router';
import { Subscription } from 'rxjs';
import { Store, select } from '@ngrx/store';

import { AppState } from 'src/app/core/store/app.state';
import { FragranceGroupModel } from 'src/app/components/shared/models/FragranceGroupModel';
import { ProductService } from 'src/app/core/services/product/product.service';
import { ProductTypesModel } from 'src/app/components/shared/models/ProductTypes';
import { CreateProductModel } from 'src/app/components/shared/models/CreateProductModel';
import { NoteModel } from 'src/app/components/shared/models/Note';
import { NotesService } from 'src/app/core/services/notes/notes.service';

@Component({
  selector: 'app-create-product',
  templateUrl: './create-product.component.html',
  styleUrls: ['./create-product.component.scss']
})
export class CreateProductComponent implements OnInit, OnDestroy {
  createProductForm;
  public fragranceGroups: FragranceGroupModel[];
  // public productGroups: FragranceGroupModel[];
  public productTypes: ProductTypesModel[];
  public notes: NoteModel[];
  private fragranceGroups$: Subscription;
  private productTypes$: Subscription;
  private notes$: Subscription;
  
  constructor(
    private fb: FormBuilder,
    private router: Router,
    private productsService: ProductService,
    private notesService: NotesService,
    private store: Store<AppState>
  ) { }

  ngOnInit(): void {
    this.productsService.getAllFragranceGroups();
    this.productsService.getAllProductTypes();
    this.productsService.getAllNotes();

    this.fragranceGroups$ = this.store
      .pipe(select(state => state.fragranceGroups.all))
      .subscribe(fragranceGroups => {
        this.fragranceGroups = fragranceGroups;
    });

    this.productTypes$ = this.store
      .pipe(select(state => state.productTypes.all))
      .subscribe(productTypes => {
        this.productTypes = productTypes;
    });

    this.notes$ = this.store
      .pipe(select(state => state.notes.all))
      .subscribe(notes => {
        this.notes = notes;
    });

    this.createProductForm = this.fb.group({ // group група от много полета form отива в <form> html
      // какво има в полето и валидатори required, че е зад. полето във втори масив, защото иначе 3-я аргумент е асинхронен валидатор
      name: ['', [Validators.required, Validators.pattern(/^[A-Z][\s\S]{2,25}$/)]], // отива в formControlName на input fullName
      productType: [null],
      productGroup: [null],
      notes: this.fb.array([]),
      description: ['', [Validators.required, Validators.minLength(20), Validators.maxLength(1000)]],
      price: ['', [Validators.required, Validators.min(10), Validators.max(2000000)]],
      picture: ['', Validators.required],
      yearOfManufacture: ['', Validators.required]
    });
  }

  createProduct() {
    if (this.createProductForm.invalid) {
      return;
    }

    const product: CreateProductModel = Object.assign({}, this.createProductForm.value);

    this.productsService.createProduct(product);
  }

  addNote(note: string) {
    this.createProductForm.pristine = false;
    this.getNotes.push(this.fb.control(note));
  }

  removeNote(note: string) {
    this.createProductForm.pristine = false;
    const noteIndex: number = this.getNotes.value.findIndex(n => n === note);
    this.getNotes.removeAt(noteIndex);
  }

  get f() {
    return this.createProductForm.controls;
  }

  get invalid() {
    return this.createProductForm.invalid;
  }

  get getNotes() {
    return this.createProductForm.get('notes') as FormArray;
  }

  ngOnDestroy() {
    if (this.fragranceGroups$) {
      this.fragranceGroups$.unsubscribe();
    }

    if (this.productTypes$) {
      this.productTypes$.unsubscribe();
    }

    if (this.notes$) {
      this.notes$.unsubscribe();
    }
  }
}

export function toFormData<T>(formValue: T) {
  const formData = new FormData();

  for ( const key of Object.keys(formValue) ) {
    const value = formValue[key];
    formData.append(key, value);
  }

  return formData;
}
