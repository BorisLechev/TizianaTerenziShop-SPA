import { NgModule } from '@angular/core';
import { Routes, RouterModule } from '@angular/router';
import { HomeComponent } from './components/home/home.component';
import { ProductsSectionComponent } from './components/products/products-section/products-section.component';
import { CartComponent } from './components/cart/cart.component';
import { PaymentComponent } from './components/payment/payment.component';
import { AdminGuard } from './core/guards/authentication/admin.guard';
import { AboutUsComponent } from './components/about-us/about-us.component';
import { AuthenticationGuard } from './core/guards/authentication/authentication.guard';
import { ContactsComponent } from './components/contacts/contacts.component';

const routes: Routes = [
  { path: '', redirectTo: 'home', pathMatch: 'full' },
  { path: 'home', component: HomeComponent },
  { path: 'about-us', component: AboutUsComponent },
  { path: 'contacts', component: ContactsComponent },
  { path: 'fragrances', component: ProductsSectionComponent },
  { path: 'cart', component: CartComponent },
  { path: 'payment', component: PaymentComponent },
  { path: 'product', loadChildren: () => import('./components/products/products.module').then(m => m.ProductsModule) },
  { path: 'admin', loadChildren: () => import('./components/admin/admin.module').then(m => m.AdminModule), canLoad: [AdminGuard] },
  { path: 'orders', loadChildren: () => import('./components/orders/orders.module').then(m => m.OrdersModule), canLoad: [AuthenticationGuard] },
  { path: '**', redirectTo: 'home' }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
