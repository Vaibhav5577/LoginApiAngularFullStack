import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';

export const routes: Routes = [

  {
    path: '',
    redirectTo: 'auth/login',
    pathMatch: 'full'
  },

  // Auth Layout
  {
    path: 'auth',

    loadComponent: () =>
      import('./layouts/auth-layout/auth-layout.component')
        .then(c => c.AuthLayoutComponent),

    children: [

      {
        path: '',
        redirectTo: 'login',
        pathMatch: 'full'
      },

      {
        path: 'login',
        loadComponent: () =>
          import('./features/auth/login/login.component')
            .then(c => c.LoginComponent)
      },

      {
        path: 'register',
        loadComponent: () =>
          import('./features/auth/register/register.component')
            .then(c => c.RegisterComponent)
      },

      {
        path: 'forgot-password',
        loadComponent: () =>
          import('./features/auth/forgot-password/forgot-password.component')
            .then(c => c.ForgotPasswordComponent)
      },

      {
        path: 'reset-password',
        loadComponent: () =>
          import('./features/auth/reset-password/reset-password.component')
            .then(c => c.ResetPasswordComponent)
      }
    ]
  },

  // Main Layout
  {
    path: '',

    canActivate: [
      authGuard
    ],

    loadComponent: () =>
      import('./layouts/main-layout/main-layout.component')
        .then(c => c.MainLayoutComponent),

    children: [

      {
        path: 'dashboard',
        loadComponent: () =>
          import('./features/dashboard/dashboard.component')
            .then(c => c.DashboardComponent)
        },
        
       {
      path: 'profile',
      loadComponent: () =>
        import('./features/profile/profile.component')
          .then(c => c.ProfileComponent)
    },

    {
      path: 'change-password',
      loadComponent: () =>
        import('./features/change-password/change-password.component')
          .then(c => c.ChangePasswordComponent)
    },

    {
      path: 'users',
      loadComponent: () =>
        import('./features/users/users.component')
          .then(c => c.UsersComponent)
    }
 

    ]
  }
];