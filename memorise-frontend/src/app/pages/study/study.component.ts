import { Component, OnInit, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { StudyService } from '../../services/study.service';
import { AuthService } from '../../services/auth.service';
import { ToastService } from '../../services/toast.service';

@Component({
  selector: 'app-study',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <div class="study-container">
      <div class="study-header">
        <a routerLink="/dashboard" class="back-btn">← Dashboard</a>
        <h2>{{ deckTitle() || 'Nauka' }}</h2>
      </div>

      @if (completed()) {
        <div class="completed-card">
          <h2>Gratulacje!</h2>
          <p>Ukończyłeś naukę tego zestawu!</p>
          <button (click)="resetAndRestart()">Resetuj i zacznij od nowa</button>
          <a routerLink="/dashboard">Wróć do dashboardu</a>
        </div>
      } @else if (card()) {
        <div class="flashcard" (click)="flip()" [class.flipped]="showBack()">
          <div class="flashcard-inner">
            <div class="flashcard-front">
              <span class="label">Przód</span>
              <p>{{ card()!.front }}</p>
            </div>
            <div class="flashcard-back">
              <span class="label">Tył</span>
              <p>{{ card()!.back }}</p>
            </div>
          </div>
        </div>

        @if (showBack()) {
          <div class="answer-buttons">
            <button class="btn-dont-know" [disabled]="answering()" (click)="answer('dont_know')">Nie wiem</button>
            <button class="btn-know" [disabled]="answering()" (click)="answer('know')">Wiem</button>
          </div>
        } @else {
          <p class="hint">Kliknij fiszkę, aby zobaczyć odpowiedź</p>
        }

        @if (feedback()) {
          <div class="feedback" [class.correct]="lastCorrect()">{{ feedback() }}</div>
        }

        <div class="progress-info">
          <span>Status: {{ statusLabel() }}</span>
          <span>Poprawne odpowiedzi z rzędu: {{ correctStreak() }}/2</span>
        </div>
      } @else if (loading()) {
        <p>Ładowanie...</p>
      } @else {
        <p class="empty">Brak kart do nauki w tym zestawie.</p>
      }
    </div>
  `,
  styles: [`
    .study-container { max-width: 600px; margin: 2rem auto; padding: 1rem; }
    .study-header { display: flex; align-items: center; gap: 1rem; margin-bottom: 2rem; }
    .back-btn { text-decoration: none; color: #2196F3; font-weight: bold; }
    .flashcard { perspective: 1000px; cursor: pointer; margin: 2rem 0; }
    .flashcard-inner { position: relative; width: 100%; min-height: 250px; transition: transform 0.6s; transform-style: preserve-3d; }
    .flashcard.flipped .flashcard-inner { transform: rotateY(180deg); }
    .flashcard-front, .flashcard-back { position: absolute; width: 100%; min-height: 250px; backface-visibility: hidden; border-radius: 16px; display: flex; flex-direction: column; justify-content: center; align-items: center; padding: 2rem; box-sizing: border-box; border: 3px solid #2196F3; }
    .flashcard-front { background: #e3f2fd; color: #0d47a1; }
    .flashcard-back { background: #ffffff; color: #1565c0; transform: rotateY(180deg); }
    .flashcard-front p, .flashcard-back p { font-size: 1.8rem; text-align: center; margin: 0; }
    .label { font-size: 0.8rem; opacity: 0.7; margin-bottom: 1rem; }
    .answer-buttons { display: flex; gap: 1rem; justify-content: center; }
    .btn-know { padding: 14px 32px; background: #4CAF50; color: white; border: none; border-radius: 12px; font-size: 1.1rem; cursor: pointer; }
    .btn-know:disabled { opacity: 0.5; cursor: not-allowed; }
    .btn-dont-know { padding: 14px 32px; background: #ef5350; color: white; border: none; border-radius: 12px; font-size: 1.1rem; cursor: pointer; }
    .btn-dont-know:disabled { opacity: 0.5; cursor: not-allowed; }
    .hint { text-align: center; color: #999; }
    .feedback { text-align: center; margin: 1rem 0; padding: 10px; border-radius: 8px; background: #ffebee; color: #c62828; }
    .feedback.correct { background: #e8f5e9; color: #2e7d32; }
    .progress-info { display: flex; justify-content: space-between; margin-top: 2rem; padding: 1rem; background: #f5f5f5; border-radius: 8px; color: #666; }
    .completed-card { text-align: center; padding: 3rem; background: white; border-radius: 16px; box-shadow: 0 4px 20px rgba(0,0,0,0.1); }
    .completed-card h2 { font-size: 2rem; }
    .completed-card button { padding: 12px 24px; background: #2196F3; color: white; border: none; border-radius: 8px; cursor: pointer; margin: 1rem 0.5rem; }
    .completed-card a { display: inline-block; padding: 12px 24px; background: #e0e0e0; color: #333; text-decoration: none; border-radius: 8px; }
    .empty { color: #999; font-style: italic; text-align: center; margin-top: 2rem; }
  `]
})
export class StudyComponent implements OnInit {
  deckId = 0;
  deckTitle = signal('');
  card = signal<{ id: number; front: string; back: string; imagePath: string | null } | null>(null);
  showBack = signal(false);
  loading = signal(true);
  completed = signal(false);
  feedback = signal('');
  lastCorrect = signal(false);
  progressStatus = signal('new');
  correctStreak = signal(0);
  answering = signal(false);

  statusLabel = computed(() => {
    const s = this.progressStatus();
    if (s === 'known') return 'Opanowana';
    if (s === 'learning') return 'W nauce';
    return 'Nowa';
  });

  constructor(
    private route: ActivatedRoute,
    private studyService: StudyService,
    public auth: AuthService,
    private toast: ToastService
  ) {}

  ngOnInit() {
    this.deckId = Number(this.route.snapshot.paramMap.get('deckId'));
    this.loadNext();
  }

  loadNext() {
    this.loading.set(true);
    this.answering.set(false);
    this.showBack.set(false);
    this.feedback.set('');
    this.studyService.getNextCard(this.deckId).subscribe({
      next: res => {
        this.loading.set(false);
        if (res.ok && res.data) {
          this.deckTitle.set(res.data.deckTitle || '');
          if (res.data.card) {
            this.card.set(res.data.card);
            this.progressStatus.set(res.data.progress?.status || 'new');
            this.correctStreak.set(res.data.progress?.correctStreak || 0);
          } else {
            this.card.set(null);
            this.completed.set(true);
          }
        }
      },
      error: err => {
        this.loading.set(false);
        const msg = err.error?.error?.message || 'Błąd ładowania zestawu';
        this.toast.show(msg, 'error');
      }
    });
  }

  flip() { this.showBack.set(!this.showBack()); }

  answer(ans: 'know' | 'dont_know') {
    const c = this.card();
    if (!c || this.answering()) return;
    this.answering.set(true);
    this.lastCorrect.set(ans === 'know');
    this.studyService.submitAnswer(c.id, ans).subscribe({
      next: res => {
        if (res.ok && res.data) {
          this.feedback.set(res.data.message);
          this.progressStatus.set(res.data.progress?.status || this.progressStatus());
          this.correctStreak.set(res.data.progress?.correctStreak || 0);
        }
        setTimeout(() => this.loadNext(), 1200);
      },
      error: err => {
        this.answering.set(false);
        const msg = err.error?.error?.message || 'Błąd zapisu odpowiedzi';
        this.toast.show(msg, 'error');
      }
    });
  }

  resetAndRestart() {
    this.studyService.resetProgress(this.deckId).subscribe({
      next: () => {
        this.completed.set(false);
        this.loadNext();
        this.toast.show('Postęp został zresetowany', 'success');
      },
      error: () => {
        this.toast.show('Błąd resetowania postępu', 'error');
      }
    });
  }
}
