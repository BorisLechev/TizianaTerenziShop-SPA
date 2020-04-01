import { GET_ALL, CREATE_PRODUCT, DELETE_REVIEW, GET_PRODUCT_REVIEWS, ADD_REVIEW, EDIT_PRODUCT, DELETE_PRODUCT } from './products.actions';
import { ProductsState } from './products.state';
import { ProductModel } from 'src/app/components/shared/models/Product';
import { Review } from 'src/app/components/shared/models/Review';
import { EditProductModel } from 'src/app/components/shared/models/EditProduct';
  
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

function editProduct(state: ProductsState, product: EditProductModel) {
  return Object.assign({}, state, {
    all: [...state.all.filter(p => p.id !== product.id), product]
  });
}

function deleteProduct(state: ProductsState, productId: string) {
  return Object.assign({}, state, {
    all: state.all.filter(p => p.id !== productId)
  });
}

function getProductReviews(state: ProductsState, reviews: Review[], productId: string) {
    const allProductsCopy = state.all.slice();
    const product = allProductsCopy.find(p => p.id === productId);

    if (product) {
      product.reviews = reviews;
    }
  
    return Object.assign({}, state, {
      all: allProductsCopy
    });
  }
  
  function addProductReview(state: ProductsState, review: Review, productId: string) {
    const allProductsCopy = state.all.slice();
    const product = allProductsCopy.find(p => p.id === productId);

    if (product) {
      product.reviews.push(review);
    }
  
    return Object.assign({}, state, {
      all: allProductsCopy
    });
  }
  
  function deleteProductReview(state: ProductsState, reviewId: string, productId: string) {
    const allProductsCopy = state.all.slice();
    const product = allProductsCopy.find(p => p.id === productId);

    if (product) {
      product.reviews = product.reviews.filter(r => r.id !== reviewId);
    }
  
    return Object.assign({}, state, {
      all: allProductsCopy
    });
  }
  
export function productsReducer (state: ProductsState = initialState, action) {
    switch (action.type) {
        case GET_ALL:
          return getAllProducts(state, action.payload);
        case CREATE_PRODUCT:
          return addProduct(state, action.payload);
	      case EDIT_PRODUCT:
          return editProduct(state, action.payload);
        case DELETE_PRODUCT:
          return deleteProduct(state, action.productId);
        case GET_PRODUCT_REVIEWS:
          return getProductReviews(state, action.reviews, action.productId);
        case ADD_REVIEW:
          return addProductReview(state, action.review, action.productId);
        case DELETE_REVIEW:
          return deleteProductReview(state, action.reviewId, action.productId);
        default:
          return state;
    }
}
  