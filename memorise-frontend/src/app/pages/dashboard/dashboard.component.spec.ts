import { ComponentFixture, TestBed } from '@angular/core/testing';
import { DashboardComponent } from './dashboard.component';
import { AuthService } from '../../services/auth.service';
import { ClassService } from '../../services/class.service';
import { DeckService } from '../../services/deck.service';
import { ToastService } from '../../services/toast.service';
import { of } from 'rxjs';
import { RouterModule } from '@angular/router';
import { NO_ERRORS_SCHEMA } from '@angular/core';

describe('DashboardComponent', () => {
  let component: DashboardComponent;
  let fixture: ComponentFixture<DashboardComponent>;

  const authStub = {
    isStudent: () => true,
    isTeacher: () => false,
    isAdmin: () => false,
    user: () => ({ firstName: 'Jan', lastName: 'Kowalski', role: 'student' })
  };

  const classServiceStub = {
    getClasses: () => of({ ok: true, data: [{ id: 1, name: 'Klasa A', description: 'Opis', joinCode: 'ABC12345', language: 'de', teacherId: 2, teacherName: 'Anna Nowak', createdAt: '2025-01-01' }], error: null }),
    joinClass: (code: string) => of({ ok: true, data: { message: 'Dołączono' }, error: null })
  };

  const deckServiceStub = {
    getClassDecks: (classId: number) => of({ ok: true, data: [{ id: 1, title: 'Zestaw 1', description: 'Opis', level: 'beginner', teacherId: 2, imageUrl: null, createdAt: '2025-01-01' }], error: null })
  };

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DashboardComponent, RouterModule.forRoot([])],
      providers: [
        { provide: AuthService, useValue: authStub },
        { provide: ClassService, useValue: classServiceStub },
        { provide: DeckService, useValue: deckServiceStub },
        ToastService
      ],
      schemas: [NO_ERRORS_SCHEMA]
    }).compileComponents();

    fixture = TestBed.createComponent(DashboardComponent);
    component = fixture.componentInstance;
  });

  it('should create', () => {
    fixture.detectChanges();
    expect(component).toBeTruthy();
  });

  it('should load classes on init', () => {
    fixture.detectChanges();
    expect(component.classes().length).toBe(1);
    expect(component.classes()[0].name).toBe('Klasa A');
  });

  it('should load student decks when student', () => {
    fixture.detectChanges();
    expect(component.decksForStudy().length).toBe(1);
    expect(component.decksForStudy()[0].title).toBe('Zestaw 1');
  });
});
