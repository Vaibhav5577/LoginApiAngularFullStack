import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';

export const routes: Routes = [
    {
        path: '',
        redirectTo: 'auth/login',
        pathMatch: 'full'
    },

    {
        path:'dashboard',

        canActivate:[
            authGuard
        ],

        loadComponent: () =>
        import('./features/dashboard/dashboard.component')
            .then(c => c.DashboardComponent)
    },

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
    }
];
