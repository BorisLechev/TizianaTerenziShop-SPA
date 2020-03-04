export interface CreateProductModel {
    name: string;
    description: string;
    price: number;
    productType: string;
    productGroup: string;
    picture: string;
    notes: string[];
    yearOfManufacture: number;
}