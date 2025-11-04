export interface LoginRequest {
  email: string;
  password: string;
}

export interface AuthToken {
  accessToken: string;
  expiresAt: number; // epoch millis
}

export interface AuthState {
  isAuthenticated: boolean;
  token: AuthToken | null;
}

export interface UserProfile {
  id: string;
  email: string;
  name: string;
}


