import { Injectable } from '@angular/core';
import { AuthState } from './auth.models';

@Injectable({ providedIn: 'root' })
export class AuthPersistenceService {
  private readonly storageKey = 'online-lessons:auth';

  load(): AuthState | null {
    if (!this.isStorageAvailable()) {
      return null;
    }

    try {
      const raw = window.localStorage.getItem(this.storageKey);
      if (!raw) {
        return null;
      }

      const parsed = JSON.parse(raw) as AuthState;
      return {
        isAuthenticated: Boolean(parsed.accessToken),
        userId: parsed.userId ?? null,
        email: parsed.email ?? null,
        displayName: parsed.displayName ?? null,
        accessToken: parsed.accessToken ?? null,
      };
    } catch (error) {
      console.warn('Auth state could not be loaded from storage.', error);
      return null;
    }
  }

  save(state: AuthState): void {
    if (!this.isStorageAvailable()) {
      return;
    }

    try {
      window.localStorage.setItem(this.storageKey, JSON.stringify(state));
    } catch (error) {
      console.warn('Auth state could not be saved to storage.', error);
    }
  }

  clear(): void {
    if (!this.isStorageAvailable()) {
      return;
    }

    try {
      window.localStorage.removeItem(this.storageKey);
    } catch (error) {
      console.warn('Auth state could not be cleared from storage.', error);
    }
  }

  private isStorageAvailable(): boolean {
    return typeof window !== 'undefined' && typeof window.localStorage !== 'undefined';
  }
}
