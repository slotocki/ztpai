import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule, RouterLink],
  template: `
    <div class="auth-container">
      <div class="auth-card">
        <img src="/logo.png" alt="MemoRise" style="display:block; margin:0 auto 1rem; max-height:80px;" />
        <h2>Logowanie</h2>
        @if (error) {
          <div class="error">{{ error }}</div>
        }
        <form (ngSubmit)="onLogin()">
          <input type="email" [(ngModel)]="email" name="email" placeholder="Email" required />
          <input type="password" [(ngModel)]="password" name="password" placeholder="Hasło" required />
          <button type="submit" [disabled]="loading">{{ loading ? 'Logowanie...' : 'Zaloguj się' }}</button>
        </form>
        <p class="link">Nie masz konta? <a routerLink="/register">Zarejestruj się</a></p>
      </div>
    </div>
  `,
  styles: [`
    .auth-container { display: flex; justify-content: center; align-items: center; min-height: 100vh; background: #f0f2f5; }
    .auth-card { background: white; padding: 2rem; border-radius: 12px; box-shadow: 0 2px 10px rgba(0,0,0,0.1); width: 100%; max-width: 400px; }
    h1 { text-align: center; color: #2196F3; margin-bottom: 0.5rem; }
    h2 { text-align: center; color: #333; margin-bottom: 1.5rem; }
    input { width: 100%; padding: 12px; margin-bottom: 1rem; border: 1px solid #ddd; border-radius: 8px; font-size: 1rem; box-sizing: border-box; }
    button { width: 100%; padding: 12px; background: #2196F3; color: white; border: none; border-radius: 8px; font-size: 1rem; cursor: pointer; }
    button:hover { background: #1976D2; }
    button:disabled { opacity: 0.6; }
    .error { background: #ffebee; color: #c62828; padding: 10px; border-radius: 8px; margin-bottom: 1rem; text-align: center; }
    .link { text-align: center; margin-top: 1rem; }
    .link a { color: #2196F3; text-decoration: none; }
  `]
})
export class LoginComponent {
  email = '';
  password = '';
  error = '';
  loading = false;

  constructor(private auth: AuthService, private router: Router) {}

  onLogin() {
    this.loading = true;
    this.error = '';
    this.auth.login(this.email, this.password).subscribe({
      next: res => {
        this.loading = false;
        if (res.ok) {
          this.router.navigate(['/dashboard']);
        } else {
          this.error = res.error?.message || 'Błąd logowania';
        }
      },
      error: err => {
        this.loading = false;
        this.error = err.error?.error?.message || 'Błąd połączenia z serwerem';
      }
    });
  }
}

