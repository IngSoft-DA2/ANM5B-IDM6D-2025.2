import { Injectable } from '@angular/core';
import { AuthToken } from '../models/auth.models';

const TOKEN_STORAGE_KEY = 'app.auth.token.v1';

@Injectable({ providedIn: 'root' })
export class TokenStorageService {
  getToken(): AuthToken | null {
    const raw = localStorage.getItem(TOKEN_STORAGE_KEY);
    if (!raw) return null;
    try {
      const parsed = JSON.parse(raw) as AuthToken;
      if (!parsed || typeof parsed.accessToken !== 'string' || typeof parsed.expiresAt !== 'number') {
        return null;
      }
      return parsed;
    } catch {
      return null;
    }
  }

  setToken(token: AuthToken): void {
    localStorage.setItem(TOKEN_STORAGE_KEY, JSON.stringify(token));
  }

  clearToken(): void {
    localStorage.removeItem(TOKEN_STORAGE_KEY);
  }

  isTokenValid(): boolean {
    const token = this.getToken();
    if (!token) return false;
    return token.expiresAt > Date.now();
  }

  getAuthorizationHeader(): string | null {
    const token = this.getToken();
    if (!token || !this.isTokenValid()) return null;
    return `Bearer ${token.accessToken}`;
  }

  getRemainingMs(): number {
    const token = this.getToken();
    if (!token) return 0;
    return Math.max(0, token.expiresAt - Date.now());
  }
}


