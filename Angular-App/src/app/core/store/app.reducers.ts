import { cartReducer } from './cart/cart.reducers';
import { productsReducer } from './products/products.reducers';
import { httpReducer } from './http/http.reducers';
import { authenticationReducer } from './authentication/authentication.reducers';
import { ordersReducer } from './orders/orders.reducers';
import { fragranceGroupsReducer } from './fragranceGroups/fragranceGroups.reducers';
import { productTypesReducer } from './productTypes/productTypes.reducers';
import { notesReducer } from './Notes/notes.reducers';
import { discountCodesReducer } from './discountCodes/discountCodes.reducers';

export const appReducers = {
    authentication: authenticationReducer,
    cart: cartReducer,
    products: productsReducer,
    http: httpReducer,
    orders: ordersReducer,
    fragranceGroups: fragranceGroupsReducer,
    productTypes: productTypesReducer,
    notes: notesReducer,
    discountCodes: discountCodesReducer
}