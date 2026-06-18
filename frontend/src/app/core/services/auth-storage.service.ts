import { Injectable, computed, signal } from '@angular/core';

import { AuthResponse } from '@/core/models/auth-response';

const TOKEN_STORAGE_KEY = 'csti.auth.token';
const USER_STORAGE_KEY = 'csti.auth.user';

@Injectable({ providedIn: 'root' })
export class AuthStorageService {
  readonly token = signal<string | null>(localStorage.getItem(TOKEN_STORAGE_KEY));
  readonly user = signal<AuthResponse | null>(this.readUser());
  readonly isAuthenticated = computed(() => Boolean(this.token()));

  setSession(response: AuthResponse): void {
    localStorage.setItem(TOKEN_STORAGE_KEY, response.token);
    localStorage.setItem(USER_STORAGE_KEY, JSON.stringify(response));
    this.token.set(response.token);
    this.user.set(response);
  }

  clear(): void {
    localStorage.removeItem(TOKEN_STORAGE_KEY);
    localStorage.removeItem(USER_STORAGE_KEY);
    this.token.set(null);
    this.user.set(null);
  }

  private readUser(): AuthResponse | null {
    const rawUser = localStorage.getItem(USER_STORAGE_KEY);

    if (!rawUser) {
      return null;
    }

    try {
      return JSON.parse(rawUser) as AuthResponse;
    } catch {
      localStorage.removeItem(USER_STORAGE_KEY);
      return null;
    }
  }
}
