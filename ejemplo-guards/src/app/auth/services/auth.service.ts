import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable, of, throwError } from 'rxjs';
import { delay, map, tap } from 'rxjs/operators';
import { AuthState, AuthToken, LoginRequest, UserProfile } from '../models/auth.models';
import { TokenStorageService } from './token-storage.service';

const MOCK_PASSWORD = 'password123';
const TOKEN_TTL_MS = 60 * 60 * 1000;

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly authStateSubject = new BehaviorSubject<AuthState>({ isAuthenticated: false, token: null });
  readonly authState$ = this.authStateSubject.asObservable();
  readonly isAuthenticated$: Observable<boolean> = this.authState$.pipe(map(s => s.isAuthenticated));

  constructor(private readonly tokenStorage: TokenStorageService) {
    const initial = this.computeInitialState();
    this.authStateSubject.next(initial);
  }

  private computeInitialState(): AuthState {
    const token = this.tokenStorage.getToken();
    const valid = this.tokenStorage.isTokenValid();
    return { isAuthenticated: !!token && valid, token: valid ? token : null };
  }

  login(request: LoginRequest): Observable<UserProfile> {
    const isValid = this.validateCredentials(request.email, request.password);
    if (!isValid) {
      return throwError(() => ({ status: 401, message: 'Invalid email or password.' })).pipe(delay(400));
    }

    const mockUser: UserProfile = {
      id: 'u_1',
      email: request.email,
      name: 'Demo User'
    };

    const token: AuthToken = {
      accessToken: this.generateFakeToken(mockUser),
      expiresAt: Date.now() + TOKEN_TTL_MS
    };

    return of(mockUser).pipe(
      delay(600),
      tap(() => this.tokenStorage.setToken(token)),
      tap(() => this.updateAuthState(token))
    );
  }

  logout(): void {
    this.tokenStorage.clearToken();
    this.authStateSubject.next({ isAuthenticated: false, token: null });
  }

  getToken(): AuthToken | null {
    return this.tokenStorage.getToken();
  }

  private updateAuthState(token: AuthToken): void {
    this.authStateSubject.next({ isAuthenticated: true, token });
  }

  private validateCredentials(email: string, password: string): boolean {
    const emailOk = /.+@.+\..+/.test(email);
    const passOk = password === MOCK_PASSWORD;
    return emailOk && passOk;
  }

  private generateFakeToken(user: UserProfile): string {
    // Simple fake token with base64 payload
    const header = btoa(JSON.stringify({ alg: 'none', typ: 'JWT' }));
    const payload = btoa(JSON.stringify({ sub: user.id, email: user.email, name: user.name, iat: Math.floor(Date.now() / 1000) }));
    const signature = 'mock';
    return `${header}.${payload}.${signature}`;
  }
}


