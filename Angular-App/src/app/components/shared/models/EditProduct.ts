export class EditProductModel {
    constructor(
        public id: string,
        public name: string,
        public description: string,
        public price: number,
        public productType: string,
        public productGroup: string,
        public picture: string,
        public notes: string[],
        public yearOfManufacture: number
    ) { }
}