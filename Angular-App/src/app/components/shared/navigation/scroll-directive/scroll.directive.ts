import { Directive, ElementRef, Renderer2, HostListener } from '@angular/core';

@Directive({
  selector: '[appScroll]'
})
export class ScrollDirective {

  constructor(
    private element: ElementRef,
    private renderer: Renderer2
  ) { }

  @HostListener('window:scroll')
  onWindowScroll() {
    if (window.pageYOffset) {
      this.renderer.addClass(this.element.nativeElement, 'white');
      document.getElementById('logo').style.filter = 'invert(1)';
      // document.getElementById('menu').style.filter = 'invert(1)';
      document.getElementById('cart').style.filter = 'invert(1)';
    } else {
      this.renderer.removeClass(this.element.nativeElement, 'white');
      document.getElementById('logo').style.filter = 'invert(0)';
      document.getElementById('menu').style.filter = 'invert(0)';
      document.getElementById('cart').style.filter = 'invert(0)';
    }
  }
}
