import { OrdersState } from './orders.state';
import { OrderModel } from 'src/app/components/shared/models/Order';
import { SUBMIT_ORDER } from './orders.actions';

const initialState: OrdersState = {
    userOrders: [],
}

function submitOrder(state: OrdersState, order: OrderModel) {
    return Object.assign({}, state, {
      userOrders: [...state.userOrders, order]
    });
}

export function ordersReducer(state: OrdersState = initialState, action) {
    switch (action.type) {
      case SUBMIT_ORDER:
        return submitOrder(state, action.payload);
      default:
        return state;
    }
}