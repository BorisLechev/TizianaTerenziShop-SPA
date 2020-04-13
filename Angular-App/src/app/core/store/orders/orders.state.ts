import { OrderModel } from 'src/app/components/shared/models/Order';

export interface OrdersState {
    readonly userOrders: OrderModel[];
    readonly pendingOrders: OrderModel[];
    readonly approvedOrders: OrderModel[]
}