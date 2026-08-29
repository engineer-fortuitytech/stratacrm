import { Routes } from '@angular/router';
export const DOCUMENT_ROUTES: Routes = [{ path: '', title: 'Documents | Strata CRM', data: { feature: 'Documents', description: 'Organize customer documents backed by secure Azure storage.', next: 'Document library' }, loadComponent: () => import('../../shared/feature-placeholder/feature-placeholder.component').then(m => m.FeaturePlaceholderComponent) }];
