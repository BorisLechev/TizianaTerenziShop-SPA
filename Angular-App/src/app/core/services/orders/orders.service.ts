import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class OrdersService {
  private readonly baseUrl = 'https://localhost:44301/api/orders/';

  constructor(private http: HttpClient) { }

  submitOrder(products: any) {
    return this.http.post(this.baseUrl + 'submit', products);
  }
}
