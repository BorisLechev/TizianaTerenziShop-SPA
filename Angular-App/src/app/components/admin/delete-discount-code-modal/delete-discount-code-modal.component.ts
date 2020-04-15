import { Component, Input } from '@angular/core';
import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';
import { DiscountCodesService } from 'src/app/core/services/discountCodes/discount-codes.service';

@Component({
  selector: 'app-delete-discount-code-modal',
  templateUrl: './delete-discount-code-modal.component.html',
  styleUrls: ['./delete-discount-code-modal.component.scss']
})
export class DeleteDiscountCodeModalComponent {
  @Input() private discountCodeId: string;

  constructor(
    public activeModal: NgbActiveModal,
    private discountCodesService: DiscountCodesService
  ) { }

  delete() {
    this.discountCodesService.deleteDiscountCode(this.discountCodeId, this.activeModal);
  }
}
