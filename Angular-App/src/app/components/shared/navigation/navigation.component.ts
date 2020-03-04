import { Component } from '@angular/core';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';

import { RegisterComponent } from '../../authentication/register/register.component';
import { LoginComponent } from '../../authentication/login/login.component';
import { CreateProductComponent } from '../../products/admin/create-product/create-product.component';

@Component({
  selector: 'app-navigation',
  templateUrl: './navigation.component.html',
  styleUrls: ['./navigation.component.scss']
})
export class NavigationComponent {

  constructor(private modalService: NgbModal) { }

  openSidebar() {
    document.getElementById('menu-drop').style.transform = 'translateX(0%)';
  }

  closeSidebar() {
    document.getElementById('menu-drop').style.transform = 'translateX(-100%)';
  }

  openRegisterModal() {
    const modalRef = this.modalService.open(RegisterComponent);
  }

  openLoginModal() {
    const modalRef = this.modalService.open(LoginComponent);
  }

  openCreateProductModal() {
    const modalRef = this.modalService.open(CreateProductComponent);
  }
}
