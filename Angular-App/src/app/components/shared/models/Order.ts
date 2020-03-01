import { OrderProduct } from './OrderProduct';

export interface OrderModel {
  id: string;
  issuer: string;
  issuerEmail: string;
  orderProducts: OrderProduct[];
  issuedOn: Date;
  status: string;
}