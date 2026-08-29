import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', title: 'Overview | Strata CRM', loadComponent: () => import('./features/dashboard/dashboard.page').then(m => m.DashboardPage) },
  { path: 'customers', loadChildren: () => import('./features/customers/customers.routes').then(m => m.CUSTOMER_ROUTES) },
  { path: 'documents', loadChildren: () => import('./features/documents/documents.routes').then(m => m.DOCUMENT_ROUTES) },
  { path: 'workflows', loadChildren: () => import('./features/workflows/workflows.routes').then(m => m.WORKFLOW_ROUTES) },
  { path: 'templates', loadChildren: () => import('./features/templates/templates.routes').then(m => m.TEMPLATE_ROUTES) },
  { path: 'status', title: 'System status | Strata CRM', loadComponent: () => import('./features/status/status.page').then(m => m.StatusPage) },
  { path: 'sign-in', title: 'Sign in | Strata CRM', loadComponent: () => import('./features/sign-in/sign-in.page').then(m => m.SignInPage) },
  { path: '**', title: 'Page not found | Strata CRM', loadComponent: () => import('./features/not-found/not-found.page').then(m => m.NotFoundPage) },
];
