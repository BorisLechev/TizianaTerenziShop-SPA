import { Component, OnInit, OnDestroy } from '@angular/core';
import { FormBuilder, Validators, FormArray } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { Subscription } from 'rxjs';
import { Store, select } from '@ngrx/store';

import { FragranceGroupModel } from 'src/app/components/shared/models/FragranceGroupModel';
import { ProductTypesModel } from 'src/app/components/shared/models/ProductTypes';
import { NoteModel } from 'src/app/components/shared/models/Note';
import { ProductsService } from 'src/app/core/services/products/products.service';
import { AppState } from 'src/app/core/store/app.state';
import { NotesService } from 'src/app/core/services/notes/notes.service';
import { EditProductModel } from 'src/app/components/shared/models/EditProduct';
import { AuthenticationService } from 'src/app/core/services/authentication/authentication.service';

@Component({
  selector: 'app-edit-product',
  templateUrl: './edit-product.component.html',
  styleUrls: ['./edit-product.component.scss']
})
export class EditProductComponent implements OnInit, OnDestroy {
  editProductForm;
  public productId: string;
  public notFoundMessage = 'PRODUCT NOT FOUND';
  public product: EditProductModel;
  public fragranceGroups: FragranceGroupModel[];
  public productTypes: ProductTypesModel[];
  public notes: NoteModel[];
  public selectedNotes: NoteModel[] = [];
  private fragranceGroups$: Subscription;
  private productTypes$: Subscription;
  private products$: Subscription;
  private notes$: Subscription;

  constructor(
    private fb: FormBuilder,
    private router: Router,
    private authService: AuthenticationService,
    private notesService: NotesService,
    private productsService: ProductsService,
    private store: Store<AppState>,
    private route: ActivatedRoute
  ) { }

  ngOnInit(): void {
    this.productsService.getAllFragranceGroups();
    this.productsService.getAllProductTypes();
    this.notesService.getAllNotes();

    this.productId = this.route.snapshot.params['id'];
    this.products$ = this.store
      .pipe(select(state => state.products.all))
      .subscribe(products => {
        this.product = products.find(product => product.id === this.productId);
        // this.product.id = this.productId;
        this.product.notes.forEach(note => {
          this.selectedNotes.push({ name: note });
        });
      });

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

    this.editProductForm = this.fb.group({ // group група от много полета form отива в <form> html
      // какво има в полето и валидатори required, че е зад. полето във втори масив, защото иначе 3-я аргумент е асинхронен валидатор
      name: [this.product.name, [Validators.required, Validators.pattern(/^[A-Z][\s\S]{2,25}$/)]], // отива в formControlName на input fullName
      productType: [this.product.productType, Validators.required],
      fragranceGroup: [this.product.fragranceGroup, Validators.required],
      notes: this.fb.array(this.product.notes),
      description: [this.product.description, [Validators.required, Validators.minLength(20), Validators.maxLength(10000)]],
      price: [this.product.price, [Validators.required, Validators.min(10), Validators.max(2000000)]],
      picture: [this.product.picture, Validators.required],
      yearOfManufacture: [this.product.yearOfManufacture, Validators.required]
    });
  }

  editProduct() {
    if (this.editProductForm.invalid || !this.authService.isAdmin()) {
      return;
    }
    
    const product: EditProductModel = Object.assign({}, this.editProductForm.value);

    this.productsService.editProduct(product, this.product.id);
  }

  addNote(note: string) {
    this.editProductForm.pristine = false;
    this.getNotes.push(this.fb.control(note));
  }

  removeNote(note: string) {
    this.editProductForm.pristine = false;
    const noteIndex: number = this.getNotes.value.findIndex(n => n === note);
    this.getNotes.removeAt(noteIndex);
  }

  get f() {
    return this.editProductForm.controls;
  }

  get invalid() {
    return this.editProductForm.invalid;
  }

  get getNotes() {
    return this.editProductForm.get('notes') as FormArray;
  }

  ngOnDestroy() {
    if (this.products$) {
      this.products$.unsubscribe();
    }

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
