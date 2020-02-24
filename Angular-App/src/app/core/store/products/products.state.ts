import { ProductModel } from 'src/app/components/shared/models/Product';

export interface ProductsState {
    readonly all: ProductModel[];
}