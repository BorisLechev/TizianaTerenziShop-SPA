import { Component } from '@angular/core';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';

import { CreateProductComponent } from '../../products/admin/create-product/create-product.component';
import { AuthenticationService } from 'src/app/core/services/authentication/authentication.service';
import { ModalService } from 'src/app/core/services/modal/modal.service';

@Component({
  selector: 'app-navigation',
  templateUrl: './navigation.component.html',
  styleUrls: ['./navigation.component.scss']
})
export class NavigationComponent {

  constructor(
    public authService: AuthenticationService,
    private modalService: ModalService,
    private bootstrapModalService: NgbModal
  ) { }

  openSidebar() {
    document.getElementById('menu-drop').style.transform = 'translateX(0%)';
  }

  closeSidebar() {
    document.getElementById('menu-drop').style.transform = 'translateX(-100%)';
  }

  openModal(id: string) {
    this.modalService.open(id);
  }

  closeModal(id: string) {
    this.modalService.close(id);
  }

  openCreateProductModal() {
    const modalRef = this.bootstrapModalService.open(CreateProductComponent);
  }

  logout() {
    this.authService.logout();
  }
}
