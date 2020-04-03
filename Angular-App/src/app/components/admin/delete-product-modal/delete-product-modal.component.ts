import { Component, Input } from '@angular/core';
import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';
import { ProductService } from 'src/app/core/services/product/product.service';

@Component({
  selector: 'app-delete-product-modal',
  templateUrl: './delete-product-modal.component.html',
  styleUrls: ['./delete-product-modal.component.scss']
})
export class DeleteProductModalComponent {
  @Input() private productId: string;

  constructor(
    public activeModal: NgbActiveModal,
    private productsService: ProductService
  ) { }

  delete() {
    this.productsService.deleteProduct(this.productId, this.activeModal);
  }
}
