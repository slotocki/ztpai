import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { ClassService } from '../../services/class.service';
import { DeckService } from '../../services/deck.service';
import { ToastService } from '../../services/toast.service';
import { SchoolClass, Deck, Card } from '../../models/models';

@Component({
  selector: 'app-teacher',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  template: `
    <div class="teacher-panel">
      <!-- TABS -->
      <div class="tabs">
        <button [class.active]="tab()==='classes'" (click)="tab.set('classes')">Klasy</button>
        <button [class.active]="tab()==='decks'" (click)="tab.set('decks')">Zestawy</button>
      </div>

      <!-- CLASSES TAB -->
      @if (tab() === 'classes') {
        <section>
          <h2>Twoje klasy</h2>
          <div class="form-row">
            <input [(ngModel)]="newClassName" placeholder="Nazwa klasy" />
            <input [(ngModel)]="newClassLang" placeholder="Język (np. en, de)" />
            <button class="btn-primary" (click)="createClass()">+ Utwórz klasę</button>
          </div>
          <div class="list">
            @for (cls of classes(); track cls.id) {
              <div class="list-item">
                <div>
                  <strong>{{ cls.name }}</strong>
                  <span class="code">Kod: {{ cls.joinCode }}</span>
                </div>
                <div style="display:flex; gap:0.5rem; align-items:center">
                  <a [routerLink]="['/class', cls.id]" style="text-decoration:none; color:#2196F3">Zarządzaj</a>
                  <button class="btn-danger" (click)="deleteClass(cls.id)">Usuń</button>
                </div>
              </div>
            } @empty { <p class="empty">Brak klas</p> }
          </div>
        </section>
      }

      <!-- DECKS TAB -->
      @if (tab() === 'decks') {
        <section>
          <h2>Twoje zestawy</h2>
          <div class="form-row">
            <input [(ngModel)]="newDeckTitle" placeholder="Tytuł zestawu" />
            <input [(ngModel)]="newDeckDesc" placeholder="Opis (opcjonalnie)" />
            <select [(ngModel)]="newDeckLevel">
              <option value="beginner">Początkujący</option>
              <option value="intermediate">Średniozaawansowany</option>
              <option value="advanced">Zaawansowany</option>
            </select>
            <button class="btn-primary" (click)="createDeck()">+ Utwórz zestaw</button>
          </div>
          <div class="list">
            @for (deck of decks(); track deck.id) {
              <div class="list-item" [class.expanded]="selectedDeck()?.id === deck.id">
                <div (click)="selectDeck(deck)" style="cursor:pointer; flex:1">
                  <strong>{{ deck.title }}</strong>
                  <span class="badge">{{ levelLabel(deck.level) }}</span>
                  <p style="margin: 0.25rem 0; color: #666">{{ deck.description || '' }}</p>
                </div>
                <button class="btn-danger" (click)="deleteDeck(deck.id); $event.stopPropagation()">Usuń</button>
              </div>

              <!-- CARDS for selected deck -->
              @if (selectedDeck()?.id === deck.id) {
                <div class="cards-section">
                  <h3>Fiszki ({{ cards().length }})</h3>
                  <div class="form-row">
                    <input [(ngModel)]="newCardFront" placeholder="Przód (np. słowo)" />
                    <input [(ngModel)]="newCardBack" placeholder="Tył (np. tłumaczenie)" />
                    <button class="btn-primary" (click)="createCard()">+ Dodaj fiszkę</button>
                  </div>
                  <div class="card-list">
                    @for (card of cards(); track card.id) {
                      <div class="card-item">
                        <span class="card-front">{{ card.front }}</span>
                        <span class="arrow">→</span>
                        <span class="card-back">{{ card.back }}</span>
                        <button class="btn-sm btn-danger" (click)="deleteCard(card.id)">✕</button>
                      </div>
                    } @empty { <p class="empty">Brak fiszek w tym zestawie</p> }
                  </div>
                </div>
              }
            } @empty { <p class="empty">Brak zestawów</p> }
          </div>
        </section>
      }
    </div>
  `,
  styles: [`
    .teacher-panel { max-width: 1000px; margin: 0 auto; padding: 1rem; }
    .tabs { display: flex; gap: 0.5rem; margin: 1.5rem 0; }
    .tabs button { padding: 10px 24px; border: 2px solid #2196F3; border-radius: 8px; background: white; color: #2196F3; cursor: pointer; font-size: 1rem; }
    .tabs button.active { background: #2196F3; color: white; }
    .form-row { display: flex; gap: 0.5rem; margin-bottom: 1rem; flex-wrap: wrap; }
    .form-row input, .form-row select { padding: 10px; border: 1px solid #ddd; border-radius: 8px; flex: 1; min-width: 150px; }
    .btn-primary { padding: 10px 20px; background: #2196F3; color: white; border: none; border-radius: 8px; cursor: pointer; white-space: nowrap; }
    .btn-danger { padding: 8px 16px; background: #ef5350; color: white; border: none; border-radius: 8px; cursor: pointer; }
    .btn-sm { padding: 4px 10px; font-size: 0.85rem; }
    .list { display: flex; flex-direction: column; gap: 0.5rem; }
    .list-item { display: flex; align-items: center; justify-content: space-between; padding: 1rem; background: white; border-radius: 10px; box-shadow: 0 1px 4px rgba(0,0,0,0.06); }
    .code { margin-left: 1rem; font-size: 0.85rem; color: #999; background: #f5f5f5; padding: 2px 8px; border-radius: 4px; }
    .badge { display: inline-block; margin-left: 0.5rem; padding: 2px 8px; border-radius: 10px; font-size: 0.75rem; background: #e8f5e9; color: #388E3C; }
    .cards-section { padding: 1rem; background: #fafafa; border-radius: 10px; margin-bottom: 0.5rem; }
    .card-list { display: flex; flex-direction: column; gap: 0.25rem; }
    .card-item { display: flex; align-items: center; gap: 0.5rem; padding: 8px 12px; background: white; border-radius: 8px; }
    .card-front { font-weight: bold; flex: 1; }
    .arrow { color: #999; }
    .card-back { flex: 1; color: #555; }
    .empty { color: #999; font-style: italic; }
  `]
})
export class TeacherComponent implements OnInit {
  tab = signal<'classes' | 'decks'>('classes');
  classes = signal<SchoolClass[]>([]);
  decks = signal<Deck[]>([]);
  cards = signal<Card[]>([]);
  selectedDeck = signal<Deck | null>(null);

  newClassName = '';
  newClassLang = '';
  newDeckTitle = '';
  newDeckDesc = '';
  newDeckLevel = 'beginner';
  newCardFront = '';
  newCardBack = '';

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
    this.loadDecks();
  }

  loadClasses() {
    this.classService.getClasses().subscribe({
      next: res => {
        if (res.ok && res.data) {
          this.classes.set(res.data);
        }
      },
      error: err => {
        this.toast.show(err.error?.error?.message || 'Błąd ładowania klas', 'error');
      }
    });
  }

  createClass() {
    if (!this.newClassName) return;
    this.classService.createClass({ name: this.newClassName, language: this.newClassLang || undefined }).subscribe({
      next: res => {
        if (res.ok) {
          this.newClassName = '';
          this.newClassLang = '';
          this.loadClasses();
          this.toast.show('Klasa została utworzona!', 'success');
        } else {
          this.toast.show(res.error?.message || 'Błąd tworzenia klasy', 'error');
        }
      },
      error: err => {
        this.toast.show(err.error?.error?.message || 'Błąd tworzenia klasy', 'error');
      }
    });
  }

  deleteClass(id: number) {
    if (!confirm('Usunąć klasę?')) return;
    this.classService.deleteClass(id).subscribe({
      next: () => {
        this.loadClasses();
        this.toast.show('Klasa została usunięta', 'success');
      },
      error: err => {
        this.toast.show(err.error?.error?.message || 'Błąd usuwania klasy', 'error');
      }
    });
  }

  loadDecks() {
    this.deckService.getTeacherDecks().subscribe({
      next: res => {
        if (res.ok && res.data) {
          this.decks.set(res.data);
        }
      },
      error: err => {
        this.toast.show(err.error?.error?.message || 'Błąd ładowania zestawów', 'error');
      }
    });
  }

  createDeck() {
    if (!this.newDeckTitle) return;
    this.deckService.createDeck({ title: this.newDeckTitle, description: this.newDeckDesc || undefined, level: this.newDeckLevel }).subscribe({
      next: res => {
        if (res.ok) {
          this.newDeckTitle = '';
          this.newDeckDesc = '';
          this.loadDecks();
          this.toast.show('Zestaw został utworzony!', 'success');
        } else {
          this.toast.show(res.error?.message || 'Błąd tworzenia zestawu', 'error');
        }
      },
      error: err => {
        this.toast.show(err.error?.error?.message || 'Błąd tworzenia zestawu', 'error');
      }
    });
  }

  deleteDeck(id: number) {
    if (!confirm('Usunąć zestaw?')) return;
    this.deckService.deleteDeck(id).subscribe({
      next: () => {
        this.loadDecks();
        this.selectedDeck.set(null);
        this.cards.set([]);
        this.toast.show('Zestaw został usunięty', 'success');
      },
      error: err => {
        this.toast.show(err.error?.error?.message || 'Błąd usuwania zestawu', 'error');
      }
    });
  }

  selectDeck(deck: Deck) {
    if (this.selectedDeck()?.id === deck.id) {
      this.selectedDeck.set(null);
      this.cards.set([]);
      return;
    }
    this.selectedDeck.set(deck);
    this.loadCards();
  }

  loadCards() {
    const deck = this.selectedDeck();
    if (!deck) return;
    this.deckService.getCards(deck.id).subscribe({
      next: res => {
        if (res.ok && res.data) this.cards.set(res.data);
      },
      error: err => {
        this.toast.show(err.error?.error?.message || 'Błąd ładowania fiszek', 'error');
      }
    });
  }

  createCard() {
    const deck = this.selectedDeck();
    if (!deck || !this.newCardFront || !this.newCardBack) return;
    this.deckService.createCard(deck.id, { front: this.newCardFront, back: this.newCardBack }).subscribe({
      next: res => {
        if (res.ok) {
          this.newCardFront = '';
          this.newCardBack = '';
          this.loadCards();
          this.toast.show('Fiszka została dodana!', 'success');
        } else {
          this.toast.show(res.error?.message || 'Błąd dodawania fiszki', 'error');
        }
      },
      error: err => {
        this.toast.show(err.error?.error?.message || 'Błąd dodawania fiszki', 'error');
      }
    });
  }

  deleteCard(cardId: number) {
    const deck = this.selectedDeck();
    if (!deck) return;
    this.deckService.deleteCard(deck.id, cardId).subscribe({
      next: () => {
        this.loadCards();
        this.toast.show('Fiszka została usunięta', 'success');
      },
      error: err => {
        this.toast.show(err.error?.error?.message || 'Błąd usuwania fiszki', 'error');
      }
    });
  }
}
