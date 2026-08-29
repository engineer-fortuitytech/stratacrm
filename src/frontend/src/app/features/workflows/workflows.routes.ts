import { Routes } from '@angular/router';
export const WORKFLOW_ROUTES: Routes = [{ path: '', title: 'Workflows | Strata CRM', data: { feature: 'Workflows', description: 'Compose safe if-this-then-that customer automations.', next: 'Workflow designer' }, loadComponent: () => import('../../shared/feature-placeholder/feature-placeholder.component').then(m => m.FeaturePlaceholderComponent) }];
