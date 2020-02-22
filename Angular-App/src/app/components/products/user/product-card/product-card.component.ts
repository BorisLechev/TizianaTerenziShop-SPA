import { Component, OnInit, Input } from '@angular/core';
import ProductCard from 'src/app/components/shared/models/ProductCard';

@Component({
  selector: 'app-product-card',
  templateUrl: './product-card.component.html',
  styleUrls: ['./product-card.component.scss']
})
export class ProductCardComponent implements OnInit {
  @Input('product')
  product: ProductCard;

  constructor() { }

  ngOnInit() {
  }

}
