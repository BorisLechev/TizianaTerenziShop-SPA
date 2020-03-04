import { Component, OnInit, OnDestroy } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';
import { Subscription } from 'rxjs';
import { Store, select } from '@ngrx/store';

import { FragranceGroupsService } from 'src/app/core/services/fragranceGroups/fragrance-groups.service';
import { AppState } from 'src/app/core/store/app.state';
import { FragranceGroupModel } from 'src/app/components/shared/models/FragranceGroupModel';
import { ProductService } from 'src/app/core/services/product/product.service';
import { ProductTypesModel } from 'src/app/components/shared/models/ProductTypes';
import { CreateProductModel } from 'src/app/components/shared/models/CreateProductModel';
import { NoteModel } from 'src/app/components/shared/models/Note';

@Component({
  selector: 'app-create-product',
  templateUrl: './create-product.component.html',
  styleUrls: ['./create-product.component.scss']
})
export class CreateProductComponent implements OnInit, OnDestroy {
  createProductForm;
  // public fragranceGroups: FragranceGroupModel[];
  public productGroups: FragranceGroupModel[];
  public productTypes: ProductTypesModel[];
  public notes: NoteModel[];
  private createProduct$: Subscription;
  // private fragranceGroups$: Subscription;
  private productGroups$: Subscription;
  private productTypes$: Subscription;
  private notes$: Subscription;
  
  constructor(
    private fb: FormBuilder,
    private router: Router,
    private fragranceGroupsService: FragranceGroupsService,
    private productsService: ProductService,
    private store: Store<AppState>,
    public activeModal: NgbActiveModal
  ) { }

  ngOnInit(): void {
    this.fragranceGroupsService.getAllFragranceGroups();

    this.productGroups$ = this.store
      .pipe(select(state => state.fragranceGroups.all))
      .subscribe(fragranceGroups => {
        this.productGroups = fragranceGroups;
    });

    this.productsService.getAllProductTypes();

    this.productTypes$ = this.store
      .pipe(select(state => state.productTypes.all))
      .subscribe(productTypes => {
        this.productTypes = productTypes;
    });

    this.productsService.getAllNotes();

    this.notes$ = this.store
      .pipe(select(state => state.notes.all))
      .subscribe(notes => {
        this.notes = notes;
    });

    this.createProductForm = this.fb.group({ // group група от много полета form отива в <form> html
      // какво има в полето и валидатори required, че е зад. полето във втори масив, защото иначе 3-я аргумент е асинхронен валидатор
      name: ['', [Validators.required, Validators.pattern(/^[A-Z][\s\S]{2,25}$/)]], // отива в formControlName на input fullName
      productType: ['', Validators.required],
      // fragranceGroup: ['', Validators.required],
      productGroup: ['', Validators.required],
      // baseNotes: ['', [Validators.required, Validators.pattern(/(?:,\s+)|(['""].+['""])(?:,\s+)/)]],
      // middleNotes: ['', [Validators.required, Validators.pattern(/(?:,\s+)|(['""].+['""])(?:,\s+)/)]],
      // topNotes: ['', [Validators.required, Validators.pattern(/(?:,\s+)|(['""].+['""])(?:,\s+)/)]],
      notes: ['', Validators.required],
      // sex: ['', Validators.required],
      // fragranceCategory: ['', Validators.required],
      description: ['', [Validators.required, Validators.minLength(20), Validators.maxLength(1000)]],
      // bottleSize: ['', [Validators.required, Validators.min(2), Validators.max(200)]],
      price: ['', [Validators.required, Validators.min(10), Validators.max(2000000)]],
      // imageUrl: ['', [Validators.required, Validators.pattern(/(https:)([/|.|\w|\s|-])*\.(?:jpg|png)/)]],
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

  get f() {
    return this.createProductForm.controls;
  }

  get invalid() {
    return this.createProductForm.invalid;
  }

  ngOnDestroy() {
    if (this.createProduct$) {
      this.createProduct$.unsubscribe();
    }

    if (this.productGroups$) {
      this.productGroups$.unsubscribe();
    }

    if (this.productTypes$) {
      this.productTypes$.unsubscribe();
    }
  }
}
