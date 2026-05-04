import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { ApiResponse, Deck, DeckDetail, Card } from '../models/models';

@Injectable({ providedIn: 'root' })
export class DeckService {
  private readonly apiUrl = environment.apiUrl;

  constructor(private http: HttpClient) {}

  getTeacherDecks(): Observable<ApiResponse<Deck[]>> {
    return this.http.get<ApiResponse<Deck[]>>(`${this.apiUrl}/teacher/decks`);
  }

  createDeck(data: { title: string; description?: string; level?: string; classIds?: number[] }): Observable<ApiResponse<DeckDetail>> {
    return this.http.post<ApiResponse<DeckDetail>>(`${this.apiUrl}/teacher/decks`, data);
  }

  getDeck(id: number): Observable<ApiResponse<DeckDetail>> {
    return this.http.get<ApiResponse<DeckDetail>>(`${this.apiUrl}/decks/${id}`);
  }

  updateDeck(id: number, data: { title: string; description?: string; level?: string }): Observable<ApiResponse<DeckDetail>> {
    return this.http.put<ApiResponse<DeckDetail>>(`${this.apiUrl}/decks/${id}`, data);
  }

  deleteDeck(id: number): Observable<ApiResponse<any>> {
    return this.http.delete<ApiResponse<any>>(`${this.apiUrl}/decks/${id}`);
  }

  getCards(deckId: number): Observable<ApiResponse<Card[]>> {
    return this.http.get<ApiResponse<Card[]>>(`${this.apiUrl}/decks/${deckId}/cards`);
  }

  createCard(deckId: number, data: { front: string; back: string }): Observable<ApiResponse<Card>> {
    return this.http.post<ApiResponse<Card>>(`${this.apiUrl}/decks/${deckId}/cards`, data);
  }

  updateCard(deckId: number, cardId: number, data: { front: string; back: string }): Observable<ApiResponse<Card>> {
    return this.http.put<ApiResponse<Card>>(`${this.apiUrl}/decks/${deckId}/cards/${cardId}`, data);
  }

  deleteCard(deckId: number, cardId: number): Observable<ApiResponse<any>> {
    return this.http.delete<ApiResponse<any>>(`${this.apiUrl}/decks/${deckId}/cards/${cardId}`);
  }

  getClassDecks(classId: number): Observable<ApiResponse<Deck[]>> {
    return this.http.get<ApiResponse<Deck[]>>(`${this.apiUrl}/classes/${classId}/decks`);
  }

  assignDeck(classId: number, deckId: number): Observable<ApiResponse<any>> {
    return this.http.post<ApiResponse<any>>(`${this.apiUrl}/classes/${classId}/decks`, { deckId });
  }

  unassignDeck(classId: number, deckId: number): Observable<ApiResponse<any>> {
    return this.http.delete<ApiResponse<any>>(`${this.apiUrl}/classes/${classId}/decks/${deckId}`);
  }
}

