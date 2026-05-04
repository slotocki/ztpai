import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { AdminService } from '../../services/admin.service';
import { ToastService } from '../../services/toast.service';
import { AuthService } from '../../services/auth.service';
import { AdminUser, AdminClass } from '../../models/models';

@Component({
  selector: 'app-admin',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="admin-panel">
      <h1>Panel administratora</h1>

      <div class="tabs">
        <button [class.active]="tab()==='users'" (click)="tab.set('users')">Użytkownicy</button>
        <button [class.active]="tab()==='classes'" (click)="tab.set('classes')">Klasy</button>
      </div>

      @if (tab() === 'users') {
        <section>
          <h2>Wszyscy użytkownicy ({{ users().length }})</h2>
          <div class="table-container">
            <table>
              <thead>
                <tr>
                  <th>ID</th>
                  <th>Imię</th>
                  <th>Nazwisko</th>
                  <th>Email</th>
                  <th>Rola</th>
                  <th>Status</th>
                  <th>Akcje</th>
                </tr>
              </thead>
              <tbody>
                @for (u of users(); track u.id) {
                  <tr>
                    <td>{{ u.id }}</td>
                    <td>{{ u.firstName }}</td>
                    <td>{{ u.lastName }}</td>
                    <td>{{ u.email }}</td>
                    <td>
                      <select [value]="u.role" (change)="changeRole(u.id, $event)">
                        <option value="student">Student</option>
                        <option value="teacher">Nauczyciel</option>
                        <option value="admin">Admin</option>
                      </select>
                    </td>
                    <td>
                      @if (u.enabled) {
                        <span class="badge enabled">Aktywny</span>
                      } @else {
                        <span class="badge disabled">Zablokowany</span>
                      }
                    </td>
                    <td>
                      @if (u.id !== auth.user()?.id) {
                        <button class="btn-sm" [class.btn-danger]="u.enabled" [class.btn-primary]="!u.enabled" (click)="toggleStatus(u.id, !u.enabled)">
                          {{ u.enabled ? 'Zablokuj' : 'Odblokuj' }}
                        </button>
                      } @else {
                        <span class="meta">Ty</span>
                      }
                    </td>
                  </tr>
                }
              </tbody>
            </table>
          </div>
        </section>
      }

      @if (tab() === 'classes') {
        <section>
          <h2>Wszystkie klasy ({{ classes().length }})</h2>
          <div class="table-container">
            <table>
              <thead>
                <tr>
                  <th>ID</th>
                  <th>Nazwa</th>
                  <th>Opis</th>
                  <th>Nauczyciel</th>
                  <th>Kod</th>
                  <th>Język</th>
                </tr>
              </thead>
              <tbody>
                @for (c of classes(); track c.id) {
                  <tr>
                    <td>{{ c.id }}</td>
                    <td>{{ c.name }}</td>
                    <td>{{ c.description || '—' }}</td>
                    <td>{{ c.teacherName || '—' }}</td>
                    <td>{{ c.joinCode }}</td>
                    <td>{{ c.language || '—' }}</td>
                  </tr>
                }
              </tbody>
            </table>
          </div>
        </section>
      }
    </div>
  `,
  styles: [`
    .admin-panel { max-width: 1100px; margin: 0 auto; padding: 1rem; }
    h1 { color: #c62828; margin-bottom: 1.5rem; }
    .tabs { display: flex; gap: 0.5rem; margin: 1.5rem 0; }
    .tabs button { padding: 10px 24px; border: 2px solid #c62828; border-radius: 8px; background: white; color: #c62828; cursor: pointer; font-size: 1rem; }
    .tabs button.active { background: #c62828; color: white; }
    section h2 { margin-top: 1rem; }
    .table-container { overflow-x: auto; }
    table { width: 100%; border-collapse: collapse; background: white; border-radius: 8px; box-shadow: 0 1px 4px rgba(0,0,0,0.08); }
    th, td { padding: 12px; text-align: left; border-bottom: 1px solid #eee; }
    th { background: #f5f5f5; font-weight: 600; }
    tr:hover { background: #fafafa; }
    select { padding: 6px; border: 1px solid #ddd; border-radius: 6px; }
    .badge { display: inline-block; padding: 4px 10px; border-radius: 12px; font-size: 0.8rem; }
    .badge.enabled { background: #e8f5e9; color: #388E3C; }
    .badge.disabled { background: #ffebee; color: #c62828; }
    .btn-sm { padding: 6px 12px; border: none; border-radius: 6px; cursor: pointer; font-size: 0.85rem; }
    .btn-danger { background: #ef5350; color: white; }
    .btn-primary { background: #2196F3; color: white; }
    .meta { color: #999; font-size: 0.85rem; }
  `]
})
export class AdminComponent implements OnInit {
  tab = signal<'users' | 'classes'>('users');
  users = signal<AdminUser[]>([]);
  classes = signal<AdminClass[]>([]);

  constructor(
    private adminService: AdminService,
    private toast: ToastService,
    public auth: AuthService
  ) {}

  ngOnInit() {
    this.loadUsers();
    this.loadClasses();
  }

  loadUsers() {
    this.adminService.getUsers().subscribe({
      next: (res) => {
        if (res.ok) {
          this.users.set(res.data ?? []);
        }
      },
      error: () => this.toast.show('Błąd pobierania użytkowników', 'error')
    });
  }

  loadClasses() {
    this.adminService.getClasses().subscribe({
      next: (res) => {
        if (res.ok) {
          this.classes.set(res.data ?? []);
        }
      },
      error: () => this.toast.show('Błąd pobierania klas', 'error')
    });
  }

  changeRole(userId: number, event: Event) {
    const role = (event.target as HTMLSelectElement).value;
    this.adminService.updateRole(userId, role).subscribe({
      next: (res) => {
        if (res.ok) {
          this.toast.show('Rola została zmieniona', 'success');
          this.loadUsers();
        } else {
          this.toast.show(res.error?.message ?? 'Błąd', 'error');
        }
      },
      error: () => this.toast.show('Błąd zmiany roli', 'error')
    });
  }

  toggleStatus(userId: number, enabled: boolean) {
    this.adminService.updateStatus(userId, enabled).subscribe({
      next: (res) => {
        if (res.ok) {
          this.toast.show('Status został zmieniony', 'success');
          this.loadUsers();
        } else {
          this.toast.show(res.error?.message ?? 'Błąd', 'error');
        }
      },
      error: () => this.toast.show('Błąd zmiany statusu', 'error')
    });
  }
}
