import { Routes } from '@angular/router';

export const ENTRY_EXIT_ROUTES: Routes = [
  {
    path: '',
    redirectTo: 'check',
    pathMatch: 'full'
  },
  {
    path: 'check',
    loadComponent: () => import('./check/check.component').then(m => m.CheckComponent)
  },
  {
    path: 'logs',
    loadComponent: () => import('./logs/logs.component').then(m => m.LogsComponent)
  },
  {
    path: 'reports',
    loadComponent: () => import('./reports/reports.component').then(m => m.ReportsComponent)
  }
];
