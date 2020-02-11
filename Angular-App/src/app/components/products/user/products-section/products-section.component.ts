import { Component, OnInit } from '@angular/core';
import { ProductCardComponent } from '../product-card/product-card.component';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-products-section',
  templateUrl: './products-section.component.html',
  styleUrls: ['./products-section.component.scss']
})
export class ProductsSectionComponent implements OnInit {
  private productsToView: ProductCardComponent[];
  private products: ProductCardComponent[];
  private products$: Subscription;

  constructor() { }

  ngOnInit() {
  }

}
