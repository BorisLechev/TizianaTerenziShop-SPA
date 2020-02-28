import { OrderProduct } from './OrderProduct';

export interface OrderModel {
  id: string;
  issuer: string;
  issuerEmail: string;
  orderProducts: OrderProduct[];
  date: Date;
  status: string;
}