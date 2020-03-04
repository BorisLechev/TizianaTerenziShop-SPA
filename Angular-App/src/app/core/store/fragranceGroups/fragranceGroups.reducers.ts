import { FragranceGroupsState } from './fragranceGroups.state';
import { FragranceGroupModel } from 'src/app/components/shared/models/FragranceGroupModel';
import { GET_ALL } from './fragranceGroups.actions';

const initialState: FragranceGroupsState = {
    all: []
};
  
function getAllFragranceGroups(state: FragranceGroupsState, fragranceGroups: FragranceGroupModel[]) {
    return Object.assign({}, state, {
      all: fragranceGroups
    });
}
  
export function fragranceGroupsReducer (state: FragranceGroupsState = initialState, action) {
    switch (action.type) {
      case GET_ALL:
        return getAllFragranceGroups(state, action.payload);
      default:
        return state;
    }
}