import { Component, OnInit, OnDestroy } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { DiscountCodesService } from 'src/app/core/services/discountCodes/discount-codes.service';
import { DiscountCodeModel } from '../../shared/models/DiscountCode';
import { Subscription } from 'rxjs';
import { Store, select } from '@ngrx/store';
import { AppState } from 'src/app/core/store/app.state';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';
import { DeleteDiscountCodeModalComponent } from '../delete-discount-code-modal/delete-discount-code-modal.component';

@Component({
  selector: 'app-discount-codes',
  templateUrl: './discount-codes.component.html',
  styleUrls: ['./discount-codes.component.scss']
})
export class DiscountCodesComponent implements OnInit, OnDestroy {
  createDiscountCodeForm;
  public notFoundMessage = 'DISCOUNT CODE NOT FOUND';
  public discountCodes: DiscountCodeModel[];
  private discountCodes$: Subscription;

  constructor(
    private discountCodesService: DiscountCodesService,
    private fb: FormBuilder,
    private store: Store<AppState>,
    private modalService: NgbModal
  ) { }

  ngOnInit(): void {
    this.discountCodesService.getAllDiscountCodes();

    this.discountCodes$ = this.store
      .pipe(select(state => state.discountCodes.all))
      .subscribe(discountCodes => {
        this.discountCodes = discountCodes;
      });

    this.createDiscountCodeForm = this.fb.group({ // group група от много полета form отива в <form> html
      // какво има в полето и валидатори required, че е зад. полето във втори масив, защото иначе 3-я аргумент е асинхронен валидатор
      name: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(30)]], // отива в formControlName на input fullName
      discount: ['', [Validators.required, Validators.min(1), Validators.max(100)]]
    });
  }

  get f() {
    return this.createDiscountCodeForm.controls;
  }

  get invalid() {
    return this.createDiscountCodeForm.invalid;
  }

  createDiscountCode() {
    if (this.createDiscountCodeForm.invalid) {
      return;
    }

    const discountCode: DiscountCodeModel = Object.assign({}, this.createDiscountCodeForm.value);
    this.createDiscountCodeForm.reset();

    this.discountCodesService.createDiscountCode(discountCode);
  }

  deleteDiscountCode(discountId: string) {
    const deleteRef = this.modalService.open(DeleteDiscountCodeModalComponent);

    deleteRef.componentInstance.discountCodeId = discountId;
    deleteRef.result
      .then((result) => {
      })
      .catch((error) => {
      });
  }

  ngOnDestroy() {
    if (this.discountCodes$) {
      this.discountCodes$.unsubscribe();
    }
  }
}
