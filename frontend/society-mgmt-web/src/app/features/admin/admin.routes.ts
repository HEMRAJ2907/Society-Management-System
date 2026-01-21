import { Routes } from '@angular/router';

export const ADMIN_ROUTES: Routes = [
  {
    path: '',
    redirectTo: 'societies',
    pathMatch: 'full'
  },
  {
    path: 'societies',
    loadComponent: () => import('./societies/societies.component').then(m => m.SocietiesComponent)
  },
  {
    path: 'residents',
    loadComponent: () => import('./residents/residents.component').then(m => m.ResidentsComponent)
  },
  {
    path: 'approvals',
    loadComponent: () => import('./approvals/approvals.component').then(m => m.ApprovalsComponent)
  },
  {
    path: 'users',
    loadComponent: () => import('./users/users.component').then(m => m.UsersComponent)
  }
];
