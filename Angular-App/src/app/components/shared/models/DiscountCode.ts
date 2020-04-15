// export interface DiscountCodeModel {
//     id: string;
//     name: string;
//     discount: number;
// }
export class DiscountCodeModel {
    constructor(
        public id: string,
        public name: string,
        public discount: number
    ) { }
}