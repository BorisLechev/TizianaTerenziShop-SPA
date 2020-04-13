import { OrderProduct } from './OrderProduct';

export interface OrderModel {
  id: string;
  issuerId: string;
  issuerEmail: string;
  issuedOn: Date;
  status: string;
  orderProducts: OrderProduct[];
}