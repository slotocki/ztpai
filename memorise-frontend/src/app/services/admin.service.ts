import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { ApiResponse, AdminUser, AdminClass, AuditLog } from '../models/models';

@Injectable({ providedIn: 'root' })
export class AdminService {
  private readonly apiUrl = environment.apiUrl;

  constructor(private http: HttpClient) {}

  getUsers(): Observable<ApiResponse<AdminUser[]>> {
    return this.http.get<ApiResponse<AdminUser[]>>(`${this.apiUrl}/admin/users`);
  }

  getClasses(): Observable<ApiResponse<AdminClass[]>> {
    return this.http.get<ApiResponse<AdminClass[]>>(`${this.apiUrl}/admin/classes`);
  }

  updateRole(userId: number, role: string): Observable<ApiResponse<any>> {
    return this.http.put<ApiResponse<any>>(`${this.apiUrl}/admin/users/${userId}/role`, { role });
  }

  updateStatus(userId: number, enabled: boolean): Observable<ApiResponse<any>> {
    return this.http.put<ApiResponse<any>>(`${this.apiUrl}/admin/users/${userId}/status`, { enabled 