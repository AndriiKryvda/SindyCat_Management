import { Routes } from '@angular/router';
import { authGuard, adminGuard } from './services/auth.guard';
import { LayoutComponent } from './components/layout/layout';
import { LoginComponent } from './components/login/login';
import { OrderListComponent } from './components/order-list/order-list';
import { OrderDetailComponent } from './components/order-detail/order-detail';
import { OrderFormComponent } from './components/order-form/order-form';
import { MyCommitmentsComponent } from './components/my-commitments/my-commitments';
import { UserManagementComponent } from './components/user-management/user-management';
import { ProfileComponent } from './components/profile/profile';

export const routes: Routes = [
  { path: 'login', component: LoginComponent },
  {
    path: '',
    component: LayoutComponent,
    canActivate: [authGuard],
    children: [
      { path: '', redirectTo: 'orders', pathMatch: 'full' },
      { path: 'orders', component: OrderListComponent },
      { path: 'orders/inactive', component: OrderListComponent, canActivate: [adminGuard], data: { inactive: true } },
      { path: 'orders/new', component: OrderFormComponent, canActivate: [adminGuard] },
      { path: 'orders/:id', component: OrderDetailComponent },
      { path: 'orders/:id/edit', component: OrderFormComponent, canActivate: [adminGuard] },
      { path: 'my-commitments', component: MyCommitmentsComponent },
      { path: 'users', component: UserManagementComponent, canActivate: [adminGuard] },
      { path: 'profile', component: ProfileComponent },
    ]
  },
  { path: '**', redirectTo: 'orders' }
];
