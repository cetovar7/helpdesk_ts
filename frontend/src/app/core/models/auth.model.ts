export interface LoginResponse {
  token: string;
  expiresAt: string;
  email: string;
  displayName: string;
  role: number;
}
