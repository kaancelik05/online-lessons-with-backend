export interface AuthResponse {
  userId: string;
  email: string;
  displayName: string;
  accessToken: string;
}

export interface AuthState {
  isAuthenticated: boolean;
  userId: string | null;
  email: string | null;
  displayName: string | null;
  accessToken: string | null;
}
