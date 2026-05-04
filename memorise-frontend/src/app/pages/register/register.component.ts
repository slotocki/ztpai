import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [FormsModule, RouterLink],
  template: `
    <div class="auth-container">
      <div class="auth-card">
        <img src="/logo.png" alt="MemoRise" style="display:block; margin:0 auto 1rem; max-height:80px;" />
        <h2>Rejestracja</h2>
        @if (error) {
          <div class="error">{{ error }}</div>
        }
        <form (ngSubmit)="onRegister()">
          <input type="text" [(ngModel)]="firstName" name="firstName" placeholder="Imię" required />
          <input type="text" [(ngModel)]="lastName" name="lastName" placeholder="Nazwisko" required />
          <input type="email" [(ngModel)]="email" name="email" placeholder="Email" required />
          <input type="password" [(ngModel)]="password" name="password" placeholder="Hasło (min. 8 znaków)" required />
          <input type="password" [(ngModel)]="confirmPassword" name="confirmPassword" placeholder="Powtórz hasło" required />
          <select [(ngModel)]="role" name="role">
            <option value="student">Uczeń</option>
            <option value="teacher">Nauczyciel</option>
          </select>
          <button type="submit" [disabled]="loading">{{ loading ? 'Rejestracja...' : 'Zarejestruj się' }}</button>
        </form>
        <p class="link">Masz już konto? <a routerLink="/login">Zaloguj się</a></p>
      </div>
    </div>
  `,
  styles: [`
    .auth-container { display: flex; justify-content: center; align-items: center; min-height: 100vh; background: #f0f2f5; }
    .auth-card { background: white; padding: 2rem; border-radius: 12px; box-shadow: 0 2px 10px rgba(0,0,0,0.1); width: 100%; max-width: 400px; }
    h1 { text-align: center; color: #2196F3; margin-bottom: 0.5rem; }
    h2 { text-align: center; color: #333; margin-bottom: 1.5rem; }
    input, select { width: 100%; padding: 12px; margin-bottom: 1rem; border: 1px solid #ddd; border-radius: 8px; font-size: 1rem; box-sizing: border-box; }
    button { width: 100%; padding: 12px; background: #2196F3; color: white; border: none; border-radius: 8px; font-size: 1rem; cursor: pointer; }
    button:hover { background: #1976D2; }
    button:disabled { opacity: 0.6; }
    .error { background: #ffebee; color: #c62828; padding: 10px; border-radius: 8px; margin-bottom: 1rem; text-align: center; }
    .link { text-align: center; margin-top: 1rem; }
    .link a { color: #2196F3; text-decoration: none; }
  `]
})
export class RegisterComponent {
  firstName = '';
  lastName = '';
  email = '';
  password = '';
  confirmPassword = '';
  role = 'student';
  error = '';
  loading = false;

  constructor(private auth: AuthService, private router: Router) {}

  onRegister() {
    this.loading = true;
    this.error = '';
    this.auth.register({
      email: this.email, password: this.password, confirmPassword: this.confirmPassword,
      firstName: this.firstName, lastName: this.lastName, role: this.role
    }).subscribe({
      next: res => {
        this.loading = false;
        if (res.ok) {
          this.router.navigate(['/dashboard']);
        } else {
          this.error = res.error?.message || 'Błąd rejestracji';
        }
      },
      error: err => {
        this.loading = false;
        this.error = err.error?.error?.message || 'Błąd połączenia z serwerem';
      }
    });
  }
}

