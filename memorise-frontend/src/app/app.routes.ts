import { Routes } from '@angular/router';
import { authGuard, teacherGuard, adminGuard, dashboardGuard, loginGuard } from './guards';

export const routes: Routes = [
  { path: '', redirectTo: '/dashboard', pathMatch: 'full' },
  { path: 'login', loadComponent: () => import('./pages/login/login.component').then(m => m.LoginComponent), canActivate: [loginGuard] },
  { path: 'register', loadComponent: () => import('./pages/register/register.component').then(m => m.RegisterComponent), canActivate: [loginGuard] },
  { path: 'dashboard', loadComponent: () => import('./pages/dashboard/dashboard.component').then(m => m.DashboardComponent), canActivate: [authGuard, dashboardGuard] },
  { path: 'teacher', loadComponent: () => import('./pages/teacher/teacher.component').then(m => m.TeacherComponent), canActivate: [authGuard, teacherGuard] },
  { path: 'admin', loadComponent: () => import('./pages/admin/admin.component').then(m => m.AdminComponent), canActivate: [authGuard, adminGuard] },
  { path: 'stats', loadComponent: () => import('./pages/stats/stats.component').then(m => m.StatsComponent), canActivate: [authGuard, dashboardGuard] },
  { path: 'class/:classId', loadComponent: () => import('./pages/class-detail/class-detail.component').then(m => m.ClassDetailComponent), canActivate: [authGuard] },
  { path: 'study/:deckId', loadComponent: () => import('./pages/study/study.component').then(m => m.StudyComponent), canActivate: [authGuard] },
  { path: '**', redirectTo: '/dashboard' }
];
