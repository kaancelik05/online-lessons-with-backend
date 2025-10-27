import type { Route } from '@angular/router';
import { AuthShellComponent } from './components/shell/auth-shell.component';

export const authRoutes: Route[] = [
  {
    path: '',
    component: AuthShellComponent,
    children: [
      {
        path: '',
        redirectTo: 'login',
        pathMatch: 'full',
      },
      {
        path: 'login',
        loadComponent: () =>
          import('./components/login/login.component').then((m) => m.LoginComponent),
      },
      {
        path: 'register',
        loadComponent: () =>
          import('./components/register/register.component').then((m) => m.RegisterComponent),
      },
    ],
  },
];
