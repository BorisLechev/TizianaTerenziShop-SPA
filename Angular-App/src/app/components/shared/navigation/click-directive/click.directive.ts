import { Directive, HostListener } from '@angular/core';
import { Router } from '@angular/router';

@Directive({
  selector: '[appClick]'
})
export class ClickDirective {
  constructor(
    private router: Router,
  ) { }

  @HostListener('click')
  onChange() {
    this.router.events.subscribe((val) => {
      if (window.location.href.endsWith('/fragrances') || window.location.href.endsWith('/orders/my')) {
        document.getElementById('logo').classList.add('black');
      } else {
        document.getElementById('logo').classList.remove('black');
      }
   });
  }
}
