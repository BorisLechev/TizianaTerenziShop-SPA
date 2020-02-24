import { CartState } from './cart/cart.state';
import { ProductsState } from './products/products.state';
import { HttpState } from './http/http.state';

export interface AppState {
    cart: CartState;
    products: ProductsState;
    http: HttpState;
}