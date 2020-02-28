import { CartState } from './cart/cart.state';
import { ProductsState } from './products/products.state';
import { HttpState } from './http/http.state';
import { AuthenticationState } from './authentication/authentication.state';
import { OrdersState } from './orders/orders.state';

export interface AppState {
    authentication: AuthenticationState;
    cart: CartState;
    products: ProductsState;
    http: HttpState;
    orders: OrdersState;
}