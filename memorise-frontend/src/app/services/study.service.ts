import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { ApiResponse, NextCardResponse, ProgressStats } from '../models/models';

@Injectable({ providedIn: 'root' })
export class StudyService {
  private readonly apiUrl = environment.apiUrl;

  constructor(private http: HttpClient) {}

  getNextCard(deckId: number): Observable<ApiResponse<NextCardResponse>> {
    return this.http.get<ApiResponse<NextCardResponse>>(`${this.apiUrl}/study/next?deckId=${deckId}`);
  }

  submitAnswer(cardId: number, answer: 'know' | 'dont_know'): Observable<ApiResponse<any>> {
    return this.http.post<ApiResponse<any>>(`${this.apiUrl}/progress/answer`, { cardId, answer });
  }

  getStats(): Observable<ApiResponse<ProgressStats>> {
    return this.http.get<ApiResponse<ProgressStats>>(`${this.apiUrl}/progress/stats`);
  }

  getDeckProgress(deckId: number): Observable<ApiResponse<any>> {
    return this.http.get<ApiResponse<any>>(`${this.apiUrl}/progress/deck/${deckId}`);
  }

  resetProgress(deckId: number): Observable<ApiResponse<any>> {
    return this.http.post<ApiResponse<any>>(`${this.apiUrl}/progress/reset/${deckId}`, {});
  }
}

