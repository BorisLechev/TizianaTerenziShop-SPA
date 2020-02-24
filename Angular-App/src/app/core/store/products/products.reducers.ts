import { GET_ALL, CREATE_PRODUCT } from './products.actions';
import { ProductsState } from './products.state';
import { ProductModel } from 'src/app/components/shared/models/Product';
  
const initialState: ProductsState = {
    all: []
}

function getAllProducts(state: ProductsState, products: ProductModel[]) {
    return Object.assign({}, state, {
        all: products
    });
}

function addProduct(state: ProductsState, product: ProductModel) {
    return Object.assign({}, state, {
        all: [...state.all, product]
    });
}
  
export function productsReducer (state: ProductsState = initialState, action) {
    switch (action.type) {
        case GET_ALL:
        return getAllProducts(state, action.payload);
        case CREATE_PRODUCT:
        return addProduct(state, action.payload);
        default:
        return state;
    }
}
  