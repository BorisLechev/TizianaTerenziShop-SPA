import { SubscribeState } from './subscribe.state';
import { SUBSCRIBE_TO_NEWSLETTERS } from './subscribe.actions';
import { SubscribeToNewslettersModel } from 'src/app/components/shared/models/SubscribeToNewsletters';

const initialState: SubscribeState = {
    all: []
};

function subscribeToNewsletters(state: SubscribeState, email: SubscribeToNewslettersModel) {
  return Object.assign({}, state, {
    all: [...state.all, email]
  });
}
  
export function subscribeReducer (state: SubscribeState = initialState, action) {
    switch (action.type) {
      case SUBSCRIBE_TO_NEWSLETTERS:
        return subscribeToNewsletters(state, action.payload);
      default:
        return state;
    }
}