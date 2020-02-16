import { Component } from '@angular/core';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';

import { LoginRegisterComponent } from '../../authentication/login-register/login-register.component';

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

  open() {
    const modalRef = this.modalService.open(LoginRegisterComponent);
  }
}
