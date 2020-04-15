import { DiscountCodeModel } from 'src/app/components/shared/models/DiscountCode';

export interface DiscountCodesState {
    readonly all: DiscountCodeModel[];
    // readonly appliedCode: any;
}