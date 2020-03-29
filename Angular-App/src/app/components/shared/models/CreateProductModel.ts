export class CreateProductModel {
    constructor(
        public name: string,
        public description: string,
        public price: number,
        public productType: string,
        public productGroup: string,
        public picture: File,
        public notes: string[],
        public yearOfManufacture: number
    ) { }
}