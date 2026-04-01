import { Injectable, signal, computed } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { tap } from 'rxjs';
import { environment } from '../../environments/environment';
import { AuthResponse, User } from '../models/models';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly api = environment.apiUrl;
  private readonly currentUser = signal<User | null>(null);

  readonly user = this.currentUser.asReadonly();
  readonly isLoggedIn = computed(() => !!this.currentUser());
  readonly isAdmin = computed(() => this.currentUser()?.role === 'Admin');

  constructor(private http: HttpClient, private router: Router) {
    this.loadFromStorage();
  }

  private loadFromStorage(): void {
    const raw = localStorage.getItem('pt_user');
    if (raw) {
      try { this.currentUser.set(JSON.parse(raw)); } catch { /* ignore */ }
    }
  }

  get token(): string | null {
    return localStorage.getItem('pt_token');
  }

  login(email: string, password: string) {
    return this.http.post<AuthResponse>(`${this.api}/auth/login`, { email, password }).pipe(
      tap(res => {
        localStorage.setItem('pt_token', res.token);
        localStorage.setItem('pt_user', JSON.stringify(res.user));
        this.currentUser.set(res.user);
      })
    );
  }

  logout(): void {
    localStorage.removeItem('pt_token');
    localStorage.removeItem('pt_user');
    this.currentUser.set(null);
    this.router.navigate(['/login']);
  }

  changePassword(currentPassword: string, newPassword: string) {
    return this.http.put(`${this.api}/users/me/password`, { currentPassword, newPassword });
  }

  updateProfile(nickname: string) {
    return this.http.put<User>(`${this.api}/users/me`, { nickname }).pipe(
      tap(user => {
        localStorage.setItem('pt_user', JSON.stringify(user));
        this.currentUser.set(user);
      })
    );
  }
}
