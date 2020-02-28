import { cartReducer } from './cart/cart.reducers';
import { productsReducer } from './products/products.reducers';
import { httpReducer } from './http/http.reducers';
import { authenticationReducer } from './authentication/authentication.reducers';
import { ordersReducer } from './orders/orders.reducers';

export const appReducers = {
    authentication: authenticationReducer,
    cart: cartReducer,
    products: productsReducer,
    http: httpReducer,
    orders: ordersReducer
}