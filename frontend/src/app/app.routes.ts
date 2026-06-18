import { Routes } from '@angular/router';
import { authGuard } from '@/core/guards/auth.guard';
import { guestGuard } from '@/core/guards/guest.guard';
import { LoginPageComponent } from '@/features/auth/pages/login-page.component';
import { ProductsPageComponent } from '@/features/products/pages/products-page.component';
import { UsersPageComponent } from '@/features/users/pages/users-page.component';
import { PortalShellComponent } from '@/shared/layout/portal-shell.component';

export const routes: Routes = [
  {
    path: 'login',
    component: LoginPageComponent,
    canActivate: [guestGuard]
  },
  {
    path: '',
    component: PortalShellComponent,
    canActivate: [authGuard],
    children: [
      {
        path: '',
        pathMatch: 'full',
        redirectTo: 'products'
      },
      {
        path: 'products',
        component: ProductsPageComponent
      },
      {
        path: 'users',
        component: UsersPageComponent
      }
    ]
  },
  {
    path: '**',
    redirectTo: ''
  }
];
