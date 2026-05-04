import { Injectable, signal } from '@angular/core';

export interface Toast {
  id: number;
  message: string;
  type: 'success' | 'error' | 'info';
}

@Injectable({ providedIn: 'root' })
export class ToastService {
  private toasts = signal<Toast[]>([]);
  readonly all = this.toasts.asReadonly();
  private counter = 0;

  show(message: string, type: 'success' | 'error' | 'info' = 'info') {
    const toast = { id: ++this.counter, message, type };
    // Defer signal update to avoid NG0100 during change detection cycles
    setTimeout(() => {
      this.toasts.update(list => [...list, toast]);
      setTimeout(() => this.remove(toast.id), 3000);
    }, 0);
  }

  remove(id: number) {
    this.toasts.update(list => list.filter(t => t.id !== id));
  }
}
