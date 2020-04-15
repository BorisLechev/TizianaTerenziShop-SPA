import { CartState } from './cart/cart.state';
import { ProductsState } from './products/products.state';
import { HttpState } from './http/http.state';
import { AuthenticationState } from './authentication/authentication.state';
import { OrdersState } from './orders/orders.state';
import { FragranceGroupsState } from './fragranceGroups/fragranceGroups.state';
import { ProductTypesState } from './productTypes/productTypes.state';
import { NotesState } from './Notes/notes.state';
import { DiscountCodesState } from './discountCodes/discountCodes.state';

export interface AppState {
    authentication: AuthenticationState;
    cart: CartState;
    products: ProductsState;
    http: HttpState;
    orders: OrdersState;
    fragranceGroups: FragranceGroupsState;
    productTypes: ProductTypesState;
    notes: NotesState;
    discountCodes: DiscountCodesState;
}