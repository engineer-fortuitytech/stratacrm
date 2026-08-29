import { Injectable, computed, signal } from '@angular/core';

export type AuthState =
  | { status: 'initializing' }
  | { status: 'anonymous' }
  | { status: 'authenticated'; displayName: string; email: string }
  | { status: 'error'; message: string };

@Injectable({ providedIn: 'root' })
export class AuthSessionService {
  private readonly session = signal<AuthState>({ status: 'anonymous' });
  readonly state = this.session.asReadonly();
  readonly displayName = computed(() => {
    const current = this.session();
    return current.status === 'authenticated' ? current.displayName : '';
  });
  readonly initials = computed(() => {
    const current = this.session();
    if (current.status !== 'authenticated') return '';
    return current.displayName.split(/\s+/).map(part => part[0]).join('').slice(0, 2).toUpperCase();
  });

  setAuthenticated(displayName: string, email: string): void {
    this.session.set({ status: 'authenticated', displayName, email });
  }

  setError(message: string): void { this.session.set({ status: 'error', message }); }
  signOut(): void { this.session.set({ status: 'anonymous' }); }
}
