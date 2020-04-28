import { DiscountCodesState } from './discountCodes.state';
import { GET_ALL, ADD_DISCOUNT_CODE, DELETE_DISCOUNT_CODE } from './discountCodes.actions';
import { DiscountCodeModel } from 'src/app/components/shared/models/DiscountCode';

const initialState: DiscountCodesState = {
    all: [],
    // appliedCode: [],
};

function addDiscountCode(state: DiscountCodesState, discountCode: DiscountCodeModel) {
  return Object.assign({}, state, {
    all: [...state.all, discountCode]
  });
}

function deleteDiscountCode(state: DiscountCodesState, discountCodeId: string) {
    return Object.assign({}, state, {
      all: state.all.filter(discountCode => discountCode.id !== discountCodeId)
    });
}
  
function getAllDiscountCodes(state: DiscountCodesState, discountCodes: DiscountCodeModel[]) {
    return Object.assign({}, state, {
      all: discountCodes
    });
}

// function applyDiscountCode(state: DiscountCodesState, discountCode: DiscountCodeModel) {
//   return Object.assign({}, state, {
//     appliedCode: [...state.all, state.all.find(code => code.name === discountCode.name)]
//   });
// }
  
export function discountCodesReducer (state: DiscountCodesState = initialState, action) {
    switch (action.type) {
      case GET_ALL:
        return getAllDiscountCodes(state, action.payload);
      case ADD_DISCOUNT_CODE:
        return addDiscountCode(state, action.payload);
      case DELETE_DISCOUNT_CODE:
        return deleteDiscountCode(state, action.discountCodeId);
      // case APPLY_DISCOUNT_CODE:
      //   return applyDiscountCode(state, action.payload);
      default:
        return state;
    }
}