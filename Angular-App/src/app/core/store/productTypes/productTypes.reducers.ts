import { ProductTypesState } from './productTypes.state';
import { ProductTypesModel } from 'src/app/components/shared/models/ProductTypes';
import { GET_ALL } from './productTypes.actions';

const initialState: ProductTypesState = {
    all: []
};
  
function getAllProductTypes(state: ProductTypesState, productTypes: ProductTypesModel[]) {
    return Object.assign({}, state, {
      all: productTypes
    });
}
  
export function productTypesReducer (state: ProductTypesState = initialState, action) {
    switch (action.type) {
      case GET_ALL:
        return getAllProductTypes(state, action.payload);
      default:
        return state;
    }
}