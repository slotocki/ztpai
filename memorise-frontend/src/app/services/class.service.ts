import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { ApiResponse, SchoolClass, ClassMember, TaskItem } from '../models/models';

@Injectable({ providedIn: 'root' })
export class ClassService {
  private readonly apiUrl = environment.apiUrl;

  constructor(private http: HttpClient) {}

  getClasses(): Observable<ApiResponse<SchoolClass[]>> {
    return this.http.get<ApiResponse<SchoolClass[]>>(`${this.apiUrl}/classes`);
  }

  getClass(id: number): Observable<ApiResponse<SchoolClass>> {
    return this.http.get<ApiResponse<SchoolClass>>(`${this.apiUrl}/classes/${id}`);
  }

  createClass(data: { name: string; description?: string; language?: string }): Observable<ApiResponse<SchoolClass>> {
    return this.http.post<ApiResponse<SchoolClass>>(`${this.apiUrl}/classes`, data);
  }

  deleteClass(id: number): Observable<ApiResponse<any>> {
    return this.http.delete<ApiResponse<any>>(`${this.apiUrl}/classes/${id}`);
  }

  joinClass(joinCode: string): Observable<ApiResponse<any>> {
    return this.http.post<ApiResponse<any>>(`${this.apiUrl}/classes/join`, { joinCode });
  }

  getMembers(classId: number): Observable<ApiResponse<ClassMember[]>> {
    return this.http.get<ApiResponse<ClassMember[]>>(`${this.apiUrl}/classes/${classId}/members`);
  }

  removeMember(classId: number, studentId: number): Observable<ApiResponse<any>> {
    return this.http.delete<ApiResponse<any>>(`${this.apiUrl}/classes/${classId}/members/${studentId}`);
  }

  getTasks(classId: number): Observable<ApiResponse<TaskItem[]>> {
    return this.http.get<ApiResponse<TaskItem[]>>(`${this.apiUrl}/classes/${classId}/tasks`);
  }

  createTask(classId: number, data: { title: string; description?: string; deckId?: number; dueDate?: string }): Observable<ApiResponse<TaskItem>> {
    return this.http.post<ApiResponse<TaskItem>>(`${this.apiUrl}/classes/${classId}/tasks`, data);
  }

  deleteTask(classId: number, taskId: number): Observable<ApiResponse<any>> {
    return this.http.delete<ApiResponse<any>>(`${this.apiUrl}/classes/${classId}/tasks/${taskId}`);
  }

  getStudentProgress(classId: number): Observable<ApiResponse<any>> {
    return this.http.get<ApiResponse<any>>(`${this.apiUrl}/classes/${classId}/student-progress`);
  }
}

