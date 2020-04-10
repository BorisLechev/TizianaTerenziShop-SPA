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
      this.renderer.addClass(document.getElementById('logo'), 'black');
    } else {
      this.renderer.removeClass(this.element.nativeElement, 'white');
      if (!(window.location.href.endsWith('/fragrances') || window.location.href.includes('/user/product/details/') || window.location.href.endsWith('/orders/my'))) {
        this.renderer.removeClass(document.getElementById('logo'), 'black');
      }
    }
  }
}
