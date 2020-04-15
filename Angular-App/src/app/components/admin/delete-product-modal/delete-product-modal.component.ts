import { Component, Input } from '@angular/core';
import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';
import { ProductsService } from 'src/app/core/services/products/products.service';

@Component({
  selector: 'app-delete-product-modal',
  templateUrl: './delete-product-modal.component.html',
  styleUrls: ['./delete-product-modal.component.scss']
})
export class DeleteProductModalComponent {
  @Input() private productId: string;

  constructor(
    public activeModal: NgbActiveModal,
    private productsService: ProductsService
  ) { }

  delete() {
    this.productsService.deleteProduct(this.productId, this.activeModal);
  }
}
