import { CartProductModel } from 'src/app/components/shared/models/CartProduct';

export interface CartState {
    readonly products: CartProductModel[];
}