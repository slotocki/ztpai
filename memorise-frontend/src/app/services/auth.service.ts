import { Injectable, signal, computed } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { environment } from '../../environments/environment';
import { ApiResponse, LoginResponse, UserProfile } from '../models/models';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly apiUrl = environment.apiUrl;
  private currentUser = signal<UserProfile | null>(null);

  user = this.currentUser.asReadonly();
  isLoggedIn = computed(() => !!this.currentUser());
  isTeacher = computed(() => this.currentUser()?.role === 'teacher');
  isStudent = computed(() => this.currentUser()?.role === 'student');
  isAdmin = computed(() => this.currentUser()?.role === 'admin');

  constructor(private http: HttpClient, private router: Router) {
    const stored = localStorage.getItem('user');
    if (stored) {
      this.currentUser.set(JSON.parse(stored));
    }
  }

  get token(): string | null {
    return localStorage.getItem('token');
  }

  register(data: { email: string; password: string; confirmPassword: string; firstName: string; lastName: string; role: string }): Observable<ApiResponse<LoginResponse>> {
    return this.http.post<ApiResponse<LoginResponse>>(`${this.apiUrl}/auth/register`, data).pipe(
      tap(res => {
        if (res.ok && res.data) {
          this.setSession(res.data);
        }
      })
    );
  }

  login(email: string, password: string): Observable<ApiResponse<LoginResponse>> {
    return this.http.post<ApiResponse<LoginResponse>>(`${this.apiUrl}/auth/login`, { email, password }).pipe(
      tap(res => {
        if (res.ok && res.data) {
          this.setSession(res.data);
        }
      })
    );
  }

  loadProfile(): Observable<ApiResponse<UserProfile>> {
    return this.http.get<ApiResponse<UserProfile>>(`${this.apiUrl}/auth/me`).pipe(
      tap(res => {
        if (res.ok && res.data) {
          this.currentUser.set(res.data);
          localStorage.setItem('user', JSON.stringify(res.data));
        }
      })
    );
  }

  logout(): void {
    localStorage.removeItem('token');
    localStorage.removeItem('user');
    this.currentUser.set(null);
    this.router.navigate(['/login']);
  }

  private setSession(data: LoginResponse): void {
    localStorage.setItem('token', data.token);
    const profile: UserProfile = {
      id: data.id, email: data.email, firstName: data.firstName,
      lastName: data.lastName, role: data.role, bio: null, enabled: true
    };
    this.currentUser.set(profile);
    localStorage.setItem('user', JSON.stringify(profile));
  }
}

