import { cartReducer } from './cart/cart.reducers';
import { productsReducer } from './products/products.reducers';
import { httpReducer } from './http/http.reducers';

export const appReducers = {
    cart: cartReducer,
    products: productsReducer,
    http: httpReducer
}