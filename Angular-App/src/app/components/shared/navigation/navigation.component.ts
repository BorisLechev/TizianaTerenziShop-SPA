import { Component } from '@angular/core';

import { AuthenticationService } from 'src/app/core/services/authentication/authentication.service';
import { ModalService } from 'src/app/core/services/modal/modal.service';

@Component({
  selector: 'app-navigation',
  templateUrl: './navigation.component.html',
  styleUrls: ['./navigation.component.scss']
})
export class NavigationComponent {
  private isOpenSidebar = false;
  private isModalOpen = false;

  constructor(
    public authService: AuthenticationService,
    private modalService: ModalService
  ) { }

  openSidebar() {
    document.getElementById('menu-drop').style.transform = 'translateX(0%)';
    this.isOpenSidebar = true;
  }

  closeSidebar() {
    document.getElementById('menu-drop').style.transform = 'translateX(-100%)';
    this.isOpenSidebar = false;
  }

  openModal(id: string) {
    this.modalService.open(id);
    this.mobileLink();
    this.isModalOpen = true;
  }

  closeModal(id: string) {
    this.modalService.close(id);
    this.isModalOpen = false;
  }

  logout() {
    this.mobileLink();

    this.authService.logout();
  }

  mobileLink() {
    if (this.isModalOpen === true && this.isOpenSidebar === true) {
        this.closeModal('authentication-modal');
        this.isOpenSidebar = false;
        this.closeSidebar();
    }
    
    if (this.isOpenSidebar === true) {
      this.closeSidebar();
      this.isOpenSidebar = false;
    }
  }
}
