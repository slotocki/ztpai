import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../services/auth.service';
import { ClassService } from '../../services/class.service';
import { DeckService } from '../../services/deck.service';
import { ToastService } from '../../services/toast.service';
import { SchoolClass, Deck } from '../../models/models';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule],
  template: `
    <div class="dashboard">
      <main>
        <h2>Twoje klasy</h2>

        @if (auth.isStudent()) {
          <div class="join-section">
            <input [(ngModel)]="joinCode" placeholder="Wpisz kod klasy (8 znaków)" maxlength="8" />
            <button (click)="joinClass()">Dołącz do klasy</button>
            @if (joinMsg) { <span class="msg" [class.error]="joinError">{{ joinMsg }}</span> }
          </div>
        }

        <div class="cards-grid">
          @for (cls of classes(); track cls.id) {
            <div class="card">
              <h3>{{ cls.name }}</h3>
              <p>{{ cls.description || 'Brak opisu' }}</p>
              <p class="meta">Język: {{ cls.language || '—' }} | Kod: {{ cls.joinCode }}</p>
              <div class="card-actions">
                <a [routerLink]="['/class', cls.id]">Szczegóły</a>
              </div>
            </div>
          } @empty {
            <p class="empty">Brak klas. {{ auth.isStudent() ? 'Dołącz do klasy za pomocą kodu.' : 'Utwórz nową klasę w panelu nauczyciela.' }}</p>
          }
        </div>

        @if (auth.isStudent() && decksForStudy().length > 0) {
          <h2>Zestawy do nauki</h2>
          <div class="cards-grid">
            @for (deck of decksForStudy(); track deck.id) {
              <div class="card deck-card">
                <h3>{{ deck.title }}</h3>
                <p>{{ deck.description || '' }}</p>
                <span class="badge">{{ levelLabel(deck.level) }}</span>
                <div class="card-actions">
                  <a [routerLink]="['/study', deck.id]">Ucz się</a>
                </div>
              </div>
            }
          </div>
        }
      </main>
    </div>
  `,
  styles: [`
    .dashboard { max-width: 1100px; margin: 0 auto; padding: 1rem; }
    main h2 { margin-top: 1.5rem; }
    .join-section { display: flex; gap: 0.5rem; margin: 1rem 0; align-items: center; }
    .join-section input { padding: 10px; border: 1px solid #ddd; border-radius: 8px; font-size: 1rem; }
    .join-section button { padding: 10px 20px; background: #4CAF50; color: white; border: none; border-radius: 8px; cursor: pointer; }
    .msg { font-size: 0.9rem; color: #4CAF50; } .msg.error { color: #c62828; }
    .cards-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(280px, 1fr)); gap: 1rem; margin-top: 1rem; }
    .card { background: white; padding: 1.5rem; border-radius: 12px; box-shadow: 0 2px 8px rgba(0,0,0,0.08); }
    .card h3 { margin: 0 0 0.5rem; color: #333; }
    .card p { color: #666; margin: 0.25rem 0; }
    .meta { font-size: 0.85rem; color: #999; }
    .card-actions { margin-top: 1rem; }
    .card-actions a { padding: 8px 16px; background: #2196F3; color: white; text-decoration: none; border-radius: 8px; }
    .badge { display: inline-block; padding: 4px 10px; border-radius: 12px; font-size: 0.8rem; background: #e8f5e9; color: #388E3C; }
    .empty { color: #999; font-style: italic; }
  `]
})
export class DashboardComponent implements OnInit {
  classes = signal<SchoolClass[]>([]);
  decksForStudy = signal<Deck[]>([]);
  joinCode = '';
  joinMsg = '';
  joinError = false;

  private readonly levelLabels: Record<string, string> = {
    beginner: 'Początkujący',
    intermediate: 'Średniozaawansowany',
    advanced: 'Zaawansowany'
  };

  levelLabel(level?: string | null) {
    if (!level) return '—';
    return this.levelLabels[level] ?? level;
  }

  constructor(
    public auth: AuthService,
    private classService: ClassService,
    private deckService: DeckService,
    private toast: ToastService
  ) {}

  ngOnInit() {
    this.loadClasses();
  }

  loadClasses() {
    this.classService.getClasses().subscribe({
      next: res => {
        if (res.ok && res.data) {
          this.classes.set(res.data);
          if (this.auth.isStudent()) {
            this.loadStudentDecks();
          }
        }
      },
      error: err => {
        this.toast.show(err.error?.error?.message || 'Błąd ładowania klas', 'error');
      }
    });
  }

  loadStudentDecks() {
    const allDecks: Deck[] = [];
    for (const cls of this.classes()) {
      this.deckService.getClassDecks(cls.id).subscribe(res => {
        if (res.ok && res.data) {
          for (const deck of res.data) {
            if (!allDecks.find(d => d.id === deck.id)) {
              allDecks.push(deck);
            }
          }
          this.decksForStudy.set([...allDecks]);
        }
      });
    }
  }

  joinClass() {
    if (!this.joinCode || this.joinCode.length !== 8) {
      this.joinMsg = 'Kod musi mieć 8 znaków';
      this.joinError = true;
      return;
    }
    this.classService.joinClass(this.joinCode).subscribe({
      next: res => {
        if (res.ok) {
          this.joinMsg = 'Dołączono do klasy!';
          this.joinError = false;
          this.joinCode = '';
          this.toast.show('Dołączono do klasy!', 'success');
          this.loadClasses();
        } else {
          this.joinMsg = res.error?.message || 'Błąd';
          this.joinError = true;
          this.toast.show(this.joinMsg, 'error');
        }
      },
      error: err => {
        this.joinMsg = err.error?.error?.message || 'Błąd';
        this.joinError = true;
        this.toast.show(this.joinMsg, 'error');
      }
    });
  }
}
