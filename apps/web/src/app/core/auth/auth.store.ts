import { Injectable, inject, signal } from '@angular/core';
import { AuthResponse, AuthState } from './auth.models';
import { AuthPersistenceService } from './auth-persistence.service';

const initialState: AuthState = {
  isAuthenticated: false,
  userId: null,
  email: null,
  displayName: null,
  accessToken: null,
};

@Injectable({ providedIn: 'root' })
export class AuthStore {
  private readonly persistence = inject(AuthPersistenceService);
  private readonly state = signal<AuthState>(initialState);

  constructor() {
    const savedState = this.persistence.load();
    if (savedState) {
      this.state.set({
        ...initialState,
        ...savedState,
        isAuthenticated: Boolean(savedState.accessToken),
      });
    }
  }

  readonly snapshot = this.state.asReadonly();

  setSession(response: AuthResponse): void {
    const nextState: AuthState = {
      isAuthenticated: true,
      userId: response.userId,
      email: response.email,
      displayName: response.displayName,
      accessToken: response.accessToken,
    };

    this.state.set(nextState);
    this.persistence.save(nextState);
  }

  clear(): void {
    this.state.set(initialState);
    this.persistence.clear();
  }

  isAuthenticated(): boolean {
    return this.state().isAuthenticated;
  }

  getValue(): AuthState {
    return this.state();
  }
}
