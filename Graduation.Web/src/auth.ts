import { reactive, readonly } from 'vue';
import { http } from './api/client';
import type { UserInfo, LoginRequest } from './api/types';

const TOKEN_KEY = 'access_token';

interface AuthState {
  user: UserInfo | null;
  loaded: boolean;
}

const state = reactive<AuthState>({
  user: null,
  loaded: false,
});

function setToken(token: string | null) {
  if (token) {
    localStorage.setItem(TOKEN_KEY, token);
    http.defaults.headers.common['Authorization'] = `Bearer ${token}`;
  } else {
    localStorage.removeItem(TOKEN_KEY);
    delete http.defaults.headers.common['Authorization'];
  }
}

function loadTokenFromStorage() {
  const token = localStorage.getItem(TOKEN_KEY);
  if (token) {
    http.defaults.headers.common['Authorization'] = `Bearer ${token}`;
  }
  return token;
}

export async function fetchUser(): Promise<void> {
  const token = loadTokenFromStorage();
  if (!token) {
    state.user = null;
    state.loaded = true;
    return;
  }

  try {
    const { data } = await http.get<UserInfo>('/auth/me');
    state.user = data;
  } catch {
    setToken(null);
    state.user = null;
  } finally {
    state.loaded = true;
  }
}

export async function login(credentials: LoginRequest): Promise<void> {
  const { data } = await http.post<{ accessToken: string }>('/auth/login', credentials);
  setToken(data.accessToken);
  await fetchUser();
}

export function logout(): void {
  setToken(null);
  state.user = null;
}

export function hasRole(role: string): boolean {
  return state.user?.roles.includes(role) ?? false;
}

export function isAdministrator(): boolean {
  return hasRole('Administrator');
}

export function isChiefTechnician(): boolean {
  return hasRole('ChiefTechnician');
}

export function isClient(): boolean {
  return hasRole('Client');
}

export function canEdit(): boolean {
  return isAdministrator() || isChiefTechnician();
}

export const auth = readonly(state);
