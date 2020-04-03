import { OrderProduct } from './OrderProduct';

export class OrderModel {
  id: string;
  issuerId: string;
  issuerEmail: string;
  issuedOn: Date;
  status: string;
  orderProducts: OrderProduct[];
}