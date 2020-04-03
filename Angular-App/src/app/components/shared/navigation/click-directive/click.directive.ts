import { Directive, ElementRef, Renderer2, HostListener } from '@angular/core';
import { Router } from '@angular/router';

@Directive({
  selector: '[appClick]'
})
export class ClickDirective {
  
  constructor(
    private element: ElementRef,
    private renderer: Renderer2,
    private router: Router,
  ) { }

  @HostListener('click')
  onChange() {
    this.router.events.subscribe((val) => {
      if (window.location.href.endsWith('/fragrances')) {
        document.getElementById('logo').classList.add('black');
      } else {
        document.getElementById('logo').classList.remove('black');
      }
   });
  }
}
