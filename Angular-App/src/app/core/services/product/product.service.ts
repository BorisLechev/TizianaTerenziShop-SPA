import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';

import ProductCard from 'src/app/components/shared/models/ProductCard';

@Injectable({
  providedIn: 'root'
})
export class ProductService {
  private readonly baseUrl = 'https://localhost:44301/api/products/';

  constructor(private http: HttpClient) { }

  getAllProducts() {
    return this.http.get<ProductCard[]>(this.baseUrl + 'all');
  }
}
