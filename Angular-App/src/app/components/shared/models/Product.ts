import { Review } from './Review';

export class ProductModel {
    id: string;
    name: string;
    description: string;
    notes: string[];
    price: number;
    quantity: number;
    picture: string;
    reviews: Review[];
}