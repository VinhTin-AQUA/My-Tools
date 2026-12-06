import { Routes } from '@angular/router';

export const routes: Routes = [
    { path: '', pathMatch: 'full', redirectTo: 'apps' },
    {
        path: 'apps',
        loadComponent: () => import('./features/apps/apps').then((m) => m.Apps),
    },
    {
        path: 'package-managers',
        loadComponent: () =>
            import('./features/package-managers/package-managers').then((m) => m.PackageManagers),
    },
    {
        path: 'find-all-files',
        loadComponent: () =>
            import('./features/find-all-files/find-all-files').then((m) => m.FindAllFiles),
    },
    {
        path: 'system-info',
        loadComponent: () => import('./features/system-info/system-info').then((m) => m.SystemInfo),
    },
    {
        path: 'about',
        loadComponent: () => import('./features/about/about').then((m) => m.About),
    },
    { path: '**', redirectTo: 'apps' },
];
