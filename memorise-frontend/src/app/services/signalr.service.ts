import { Injectable, signal } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { environment } from '../../environments/environment';

export interface LiveProgressEvent {
  studentId: number;
  studentName: string | null;
  deckId: number;
  deckTitle: string;
  correct: boolean;
  status: string;
  correctStreak: number;
  wrongStreak: number;
  timestamp: string;
}

@Injectable({ providedIn: 'root' })
export class SignalrService {
  private hubConnection: signalR.HubConnection | null = null;
  private connected = signal(false);
  readonly isConnected = this.connected.asReadonly();

  latestEvent = signal<LiveProgressEvent | null>(null);

  startConnection(classId: number) {
    if (this.hubConnection) {
      this.hubConnection.stop();
    }

    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl(`${environment.apiUrl.replace('/api', '')}/hubs/class-progress`, {
        accessTokenFactory: () => localStorage.getItem('token') || ''
      })
      .withAutomaticReconnect()
      .build();

    this.hubConnection
      .start()
      .then(() => {
        this.connected.set(true);
        this.hubConnection?.invoke('JoinClassGroup', classId);
      })
      .catch(err => console.error('SignalR error:', err));

    this.hubConnection.on('StudentProgressUpdated', (event: LiveProgressEvent) => {
      this.latestEvent.set(event);
    });

    this.hubConnection.onreconnecting(() => this.connected.set(false));
    this.hubConnection.onreconnected(() => this.connected.set(true));
  }

  stopConnection() {
    this.hubConnection?.stop();
    this.hubConnection = null;
    this.connected.set(false);
  }
}
