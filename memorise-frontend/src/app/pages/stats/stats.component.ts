import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { StudyService } from '../../services/study.service';
import { ToastService } from '../../services/toast.service';
import { AuthService } from '../../services/auth.service';
import { ProgressStats, DeckProgress } from '../../models/models';

@Component({
  selector: 'app-stats',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <div class="stats-page">
      <h1>Twoje statystyki nauki</h1>

      @if (loading()) {
        <p class="loading">Ładowanie...</p>
      } @else if (!stats()) {
        <p class="empty">Brak danych statystycznych.</p>
      } @else {
        <div class="overall">
          <div class="stat-box">
            <span class="stat-value">{{ stats()!.overall.totalStudied }}</span>
            <span class="stat-label">Przerobione fiszki</span>
          </div>
          <div class="stat-box known">
            <span class="stat-value">{{ stats()!.overall.totalKnown }}</span>
            <span class="stat-label">Opanowane</span>
          </div>
          <div class="stat-box learning">
            <span class="stat-value">{{ stats()!.overall.totalLearning }}</span>
            <span class="stat-label">W trakcie nauki</span>
          </div>
        </div>

        <h2>Postęp w zestawach</h2>
        <div class="deck-list">
          @for (d of stats()!.byDeck; track d.deckId) {
            <div class="deck-item">
              <div class="deck-info">
                <strong>{{ d.deckTitle }}</strong>
                <span class="meta" *ngIf="d.className">{{ d.className }}</span>
              </div>
              <div class="deck-bar">
                <div class="bar-bg">
                  <div class="bar-fill" [style.width.%]="d.progress"></div>
                </div>
                <span class="bar-label">{{ d.progress }}%</span>
              </div>
              <div class="deck-counts">
                <span>{{ d.totalCards }} fiszek</span>
                <span>{{ d.knownCards }} znanych</span>
                <span>{{ d.learningCards }} w nauce</span>
              </div>
              <div class="deck-actions">
                <a [routerLink]="['/study', d.deckId]">Ucz się</a>
              </div>
            </div>
          } @empty {
            <p class="empty">Nie masz jeszcze żadnych statystyk. Zacznij naukę!</p>
          }
        </div>
      }
    </div>
  `,
  styles: [`
    .stats-page { max-width: 900px; margin: 0 auto; padding: 1rem; }
    h1 { margin-bottom: 1.5rem; }
    .overall { display: flex; gap: 1rem; margin-bottom: 2rem; flex-wrap: wrap; }
    .stat-box { flex: 1; min-width: 150px; background: white; padding: 1.5rem; border-radius: 12px; box-shadow: 0 2px 8px rgba(0,0,0,0.08); text-align: center; }
    .stat-value { display: block; font-size: 2.5rem; font-weight: bold; color: #333; }
    .stat-label { color: #666; font-size: 0.9rem; }
    h2 { margin-top: 2rem; }
    .deck-list { display: flex; flex-direction: column; gap: 1rem; }
    .deck-item { background: white; padding: 1.2rem; border-radius: 12px; box-shadow: 0 2px 8px rgba(0,0,0,0.08); }
    .deck-info { display: flex; justify-content: space-between; align-items: center; margin-bottom: 0.75rem; }
    .deck-info strong { font-size: 1.1rem; }
    .meta { font-size: 0.85rem; color: #999; }
    .deck-bar { display: flex; align-items: center; gap: 0.75rem; margin-bottom: 0.75rem; }
    .bar-bg { flex: 1; height: 12px; background: #eee; border-radius: 6px; overflow: hidden; }
    .bar-fill { height: 100%; background: #2196F3; border-radius: 6px; transition: width 0.5s ease; }
    .bar-label { font-size: 0.9rem; font-weight: bold; color: #2196F3; min-width: 40px; text-align: right; }
    .deck-counts { display: flex; gap: 1rem; font-size: 0.85rem; color: #666; margin-bottom: 0.75rem; }
    .deck-actions a { padding: 8px 16px; background: #2196F3; color: white; text-decoration: none; border-radius: 8px; font-size: 0.9rem; }
    .empty { color: #999; font-style: italic; }
    .loading { color: #666; font-style: italic; }
  `]
})
export class StatsComponent implements OnInit {
  stats = signal<ProgressStats | null>(null);
  loading = signal(true);

  constructor(
    private studyService: StudyService,
    private toast: ToastService,
    public auth: AuthService
  ) {}

  ngOnInit() {
    this.loadStats();
  }

  loadStats() {
    this.studyService.getStats().subscribe({
      next: res => {
        this.loading.set(false);
        if (res.ok && res.data) {
          this.stats.set(res.data);
        }
      },
      error: err => {
        this.loading.set(false);
        this.toast.show(err.error?.error?.message || 'Błąd ładowania statystyk', 'error');
      }
    });
  }
}
