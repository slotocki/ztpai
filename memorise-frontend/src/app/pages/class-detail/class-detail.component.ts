import { Component, OnInit, signal, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink, Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../services/auth.service';
import { ClassService } from '../../services/class.service';
import { DeckService } from '../../services/deck.service';
import { ToastService } from '../../services/toast.service';
import { SignalrService } from '../../services/signalr.service';
import { SchoolClass, ClassMember, Deck, TaskItem } from '../../models/models';

@Component({
  selector: 'app-class-detail',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule],
  template: `
    <div class="page">
      <a routerLink="/dashboard" class="back">← Dashboard</a>

      @if (loading()) {
        <p class="loading">Ładowanie...</p>
      } @else if (!schoolClass()) {
        <p class="empty">Nie udało się załadować szczegółów klasy.</p>
      } @else {
        <h1>{{ schoolClass()!.name }}</h1>
        <p>{{ schoolClass()!.description || '' }}</p>
        <p class="meta">Język: {{ schoolClass()!.language || '—' }} | Kod: <strong>{{ schoolClass()!.joinCode }}</strong></p>

        <!-- Live Progress (teacher/admin only) -->
        @if (auth.isTeacher() || auth.isAdmin()) {
          <div class="live-indicator">
            <span class="dot" [class.online]="signalr.isConnected()"></span>
            {{ signalr.isConnected() ? 'Postępy na żywo aktywne' : 'Łączenie...' }}
          </div>

          @if (signalr.latestEvent()) {
            <div class="live-toast">
              <strong>{{ signalr.latestEvent()!.studentName }}</strong>
              {{ signalr.latestEvent()!.correct ? 'opanował fiszkę' : 'uczy się dalej' }}
              w <em>{{ signalr.latestEvent()!.deckTitle }}</em>
              (seria: {{ signalr.latestEvent()!.correctStreak }})
            </div>
          }

          <h2>Postępy uczniów</h2>
          <div class="progress-list">
            @for (sp of studentProgress(); track sp.studentId) {
              <div class="progress-card">
                <div class="student-header">
                  <strong>{{ sp.studentName }}</strong>
                  <span class="meta">{{ sp.email }}</span>
                </div>
                @for (d of sp.decks; track d.deckId) {
                  <div class="deck-progress">
                    <div class="deck-title">{{ d.deckTitle }}</div>
                    <div class="bar-bg">
                      <div class="bar-fill" [style.width.%]="d.progress"></div>
                    </div>
                    <div class="deck-stats">
                      <span>{{ d.progress }}%</span>
                      <span class="counts"> {{ d.knownCards }} /  {{ d.totalCards }}</span>
                    </div>
                  </div>
                } @empty {
                  <p class="empty">Brak przypisanych zestawów</p>
                }
              </div>
            } @empty {
              <p class="empty">Brak uczniów w klasie</p>
            }
          </div>
        }

        <!-- Decks -->
        <h2>Zestawy fiszek</h2>
        <div class="grid">
          @for (deck of decks(); track deck.id) {
            <div class="card">
              <h3>{{ deck.title }}</h3>
              <p>{{ deck.description || '' }}</p>
              <span class="badge">{{ levelLabel(deck.level) }}</span>
              @if (auth.isStudent()) {
                <a [routerLink]="['/study', deck.id]" class="study-btn">Ucz się</a>
              }
              @if (auth.isTeacher() || auth.isAdmin()) {
                <button class="btn-sm btn-danger" (click)="unassignDeck(deck.id)">Odepnij</button>
              }
            </div>
          } @empty { <p class="empty">Brak zestawów</p> }
        </div>

        @if (auth.isTeacher() || auth.isAdmin()) {
          <div class="form-row">
            <select [(ngModel)]="selectedDeckId">
              <option [ngValue]="null">-- Wybierz zestaw --</option>
              @for (deck of teacherDecks(); track deck.id) {
                <option [ngValue]="deck.id">{{ deck.title }}</option>
              }
            </select>
            <button class="btn-primary" (click)="assignDeck()">+ Przypisz zestaw</button>
          </div>
        }

        <!-- Tasks -->
        <h2>Zadania</h2>
        @if (auth.isTeacher() || auth.isAdmin()) {
          <div class="form-row">
            <input [(ngModel)]="newTaskTitle" placeholder="Tytuł zadania" />
            <input [(ngModel)]="newTaskDesc" placeholder="Opis (opcjonalnie)" />
            <input type="date" [(ngModel)]="newTaskDueDate" />
            <select [(ngModel)]="newTaskDeckId">
              <option [ngValue]="null">-- Brak zestawu --</option>
              @for (deck of decks(); track deck.id) {
                <option [ngValue]="deck.id">{{ deck.title }}</option>
              }
            </select>
            <button class="btn-primary" (click)="createTask()">+ Dodaj zadanie</button>
          </div>
        }
        <div class="list">
          @for (task of tasks(); track task.id) {
            <div class="list-item">
              <div>
                <strong>{{ task.title }}</strong>
                <p style="margin: 0.25rem 0; color: #666">{{ task.description || '' }}</p>
                @if (task.dueDate) { <span class="meta">Termin: {{ task.dueDate | date:'dd.MM.yyyy' }}</span> }
                @if (task.deckTitle) { <span class="badge">Zestaw: {{ task.deckTitle }}</span> }
              </div>
              @if (auth.isTeacher() || auth.isAdmin()) {
                <button class="btn-sm btn-danger" (click)="deleteTask(task.id)">Usuń</button>
              }
            </div>
          } @empty { <p class="empty">Brak zadań</p> }
        </div>

        <!-- Members (teacher only) -->
        @if (auth.isTeacher() || auth.isAdmin()) {
          <h2>Członkowie ({{ members().length }})</h2>
          <div class="list">
            @for (m of members(); track m.id) {
              <div class="list-item">
                <span>{{ m.firstName }} {{ m.lastName }} ({{ m.email }})</span>
                <div>
                  <span class="meta">Dołączył: {{ m.joinedAt | date:'dd.MM.yyyy' }}</span>
                  <button class="btn-sm btn-danger" style="margin-left: 0.5rem" (click)="removeMember(m.studentId)">Usuń</button>
                </div>
              </div>
            } @empty { <p class="empty">Brak uczniów</p> }
          </div>
        }
      }
    </div>
  `,
  styles: [`
    .page { max-width: 900px; margin: 0 auto; padding: 1rem; }
    .back { text-decoration: none; color: #2196F3; font-weight: bold; }
    h1 { margin-top: 1rem; }
    .meta { font-size: 0.85rem; color: #999; }
    .grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(250px, 1fr)); gap: 1rem; margin: 1rem 0; }
    .card { background: white; padding: 1.2rem; border-radius: 12px; box-shadow: 0 2px 8px rgba(0,0,0,0.08); }
    .card h3 { margin: 0 0 0.5rem; }
    .badge { display: inline-block; padding: 2px 8px; border-radius: 10px; font-size: 0.75rem; background: #e8f5e9; color: #388E3C; margin-right: 0.5rem; }
    .study-btn { display: inline-block; margin-top: 0.5rem; padding: 8px 16px; background: #2196F3; color: white; text-decoration: none; border-radius: 8px; }
    .btn-sm { padding: 4px 10px; font-size: 0.85rem; }
    .btn-danger { background: #ef5350; color: white; border: none; border-radius: 6px; cursor: pointer; }
    .btn-primary { padding: 8px 16px; background: #2196F3; color: white; border: none; border-radius: 8px; cursor: pointer; }
    .list { display: flex; flex-direction: column; gap: 0.5rem; }
    .list-item { display: flex; justify-content: space-between; align-items: center; padding: 0.75rem 1rem; background: white; border-radius: 8px; box-shadow: 0 1px 4px rgba(0,0,0,0.06); }
    .empty { color: #999; font-style: italic; }
    .loading { color: #666; font-style: italic; margin-top: 1rem; }
    .form-row { display: flex; gap: 0.5rem; margin: 1rem 0; flex-wrap: wrap; align-items: center; }
    .form-row input, .form-row select { padding: 8px; border: 1px solid #ddd; border-radius: 8px; font-size: 0.95rem; }
    .form-row input[type="date"] { min-width: 140px; }
    .live-indicator { display: flex; align-items: center; gap: 0.5rem; margin: 1rem 0; font-size: 0.9rem; color: #666; }
    .dot { width: 10px; height: 10px; border-radius: 50%; background: #ccc; }
    .dot.online { background: #4CAF50; animation: pulse 1.5s infinite; }
    @keyframes pulse { 0% { opacity: 1; } 50% { opacity: 0.5; } 100% { opacity: 1; } }
    .live-toast { background: #e3f2fd; padding: 0.75rem 1rem; border-radius: 8px; margin-bottom: 1rem; color: #1565C0; font-size: 0.95rem; animation: fadeIn 0.3s ease; }
    @keyframes fadeIn { from { opacity: 0; transform: translateY(-5px); } to { opacity: 1; transform: translateY(0); } }
    .progress-list { display: flex; flex-direction: column; gap: 1rem; margin: 1rem 0; }
    .progress-card { background: white; padding: 1rem; border-radius: 12px; box-shadow: 0 2px 8px rgba(0,0,0,0.08); }
    .student-header { display: flex; justify-content: space-between; align-items: center; margin-bottom: 0.75rem; }
    .deck-progress { margin-bottom: 0.75rem; }
    .deck-title { font-size: 0.9rem; color: #555; margin-bottom: 0.25rem; }
    .bar-bg { height: 10px; background: #eee; border-radius: 5px; overflow: hidden; }
    .bar-fill { height: 100%; background: #2196F3; border-radius: 5px; transition: width 0.5s ease; }
    .deck-stats { display: flex; justify-content: space-between; font-size: 0.85rem; color: #666; margin-top: 0.25rem; }
    .counts { font-size: 0.8rem; }
  `]
})
export class ClassDetailComponent implements OnInit, OnDestroy {
  schoolClass = signal<SchoolClass | null>(null);
  decks = signal<Deck[]>([]);
  tasks = signal<TaskItem[]>([]);
  members = signal<ClassMember[]>([]);
  teacherDecks = signal<Deck[]>([]);
  studentProgress = signal<any[]>([]);
  loading = signal(true);
  classId = 0;

  newTaskTitle = '';
  newTaskDesc = '';
  newTaskDueDate = '';
  newTaskDeckId: number | null = null;
  selectedDeckId: number | null = null;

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
    private route: ActivatedRoute,
    private router: Router,
    public auth: AuthService,
    private classService: ClassService,
    private deckService: DeckService,
    private toast: ToastService,
    public signalr: SignalrService
  ) {}

  ngOnInit() {
    this.classId = Number(this.route.snapshot.paramMap.get('classId'));
    this.loadData();
    if (this.auth.isTeacher() || this.auth.isAdmin()) {
      this.deckService.getTeacherDecks().subscribe({
        next: res => {
          if (res.ok && res.data) this.teacherDecks.set(res.data);
        },
        error: () => { /* ignore */ }
      });
      this.loadStudentProgress();
      this.signalr.startConnection(this.classId);
    }
  }

  ngOnDestroy() {
    this.signalr.stopConnection();
  }

  loadData() {
    this.loading.set(true);
    this.classService.getClass(this.classId).subscribe({
      next: res => {
        if (res.ok && res.data) {
          this.schoolClass.set(res.data);
        } else {
          this.toast.show(res.error?.message || 'Błąd ładowania klasy', 'error');
          this.router.navigate(['/dashboard']);
        }
        this.loading.set(false);
      },
      error: err => {
        this.loading.set(false);
        const msg = err.error?.error?.message || 'Brak dostępu do klasy';
        this.toast.show(msg, 'error');
        this.router.navigate(['/dashboard']);
      }
    });

    this.deckService.getClassDecks(this.classId).subscribe({
      next: res => {
        if (res.ok && res.data) this.decks.set(res.data);
      },
      error: () => { /* ignore */ }
    });

    this.classService.getTasks(this.classId).subscribe({
      next: res => {
        if (res.ok && res.data) this.tasks.set(res.data);
      },
      error: () => { /* ignore */ }
    });

    if (this.auth.isTeacher() || this.auth.isAdmin()) {
      this.classService.getMembers(this.classId).subscribe({
        next: res => {
          if (res.ok && res.data) this.members.set(res.data);
        },
        error: () => { /* ignore */ }
      });
    }
  }

  loadStudentProgress() {
    this.classService.getStudentProgress(this.classId).subscribe({
      next: res => {
        if (res.ok && res.data) {
          this.studentProgress.set(res.data);
        }
      },
      error: () => { /* ignore */ }
    });
  }

  createTask() {
    if (!this.newTaskTitle) return;
    this.classService.createTask(this.classId, {
      title: this.newTaskTitle,
      description: this.newTaskDesc || undefined,
      deckId: this.newTaskDeckId ?? undefined,
      dueDate: this.newTaskDueDate || undefined
    }).subscribe({
      next: res => {
        if (res.ok) {
          this.newTaskTitle = '';
          this.newTaskDesc = '';
          this.newTaskDueDate = '';
          this.newTaskDeckId = null;
          this.loadData();
          this.toast.show('Zadanie zostało dodane!', 'success');
        } else {
          this.toast.show(res.error?.message || 'Błąd dodawania zadania', 'error');
        }
      },
      error: err => {
        this.toast.show(err.error?.error?.message || 'Błąd dodawania zadania', 'error');
      }
    });
  }

  deleteTask(taskId: number) {
    if (!confirm('Usunąć zadanie?')) return;
    this.classService.deleteTask(this.classId, taskId).subscribe({
      next: () => {
        this.loadData();
        this.toast.show('Zadanie zostało usunięte', 'success');
      },
      error: err => {
        this.toast.show(err.error?.error?.message || 'Błąd usuwania zadania', 'error');
      }
    });
  }

  assignDeck() {
    if (!this.selectedDeckId) return;
    this.deckService.assignDeck(this.classId, this.selectedDeckId).subscribe({
      next: () => {
        this.selectedDeckId = null;
        this.loadData();
        this.toast.show('Zestaw przypisany do klasy!', 'success');
      },
      error: err => {
        this.toast.show(err.error?.error?.message || 'Błąd przypisywania zestawu', 'error');
      }
    });
  }

  unassignDeck(deckId: number) {
    if (!confirm('Odepnąć zestaw od klasy?')) return;
    this.deckService.unassignDeck(this.classId, deckId).subscribe({
      next: () => {
        this.loadData();
        this.toast.show('Zestaw odpięty od klasy', 'success');
      },
      error: err => {
        this.toast.show(err.error?.error?.message || 'Błąd odpinania zestawu', 'error');
      }
    });
  }

  removeMember(studentId: number) {
    if (!confirm('Usunąć ucznia z klasy?')) return;
    this.classService.removeMember(this.classId, studentId).subscribe({
      next: () => {
        this.loadData();
        this.loadStudentProgress();
        this.toast.show('Uczeń został usunięty z klasy', 'success');
      },
      error: err => {
        this.toast.show(err.error?.error?.message || 'Błąd usuwania ucznia', 'error');
      }
    });
  }
}
