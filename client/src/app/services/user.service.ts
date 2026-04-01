import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { User } from '../models/models';

@Injectable({ providedIn: 'root' })
export class UserService {
  private readonly api = `${environment.apiUrl}/users`;

  constructor(private http: HttpClient) {}

  getAll() {
    return this.http.get<User[]>(this.api);
  }

  getById(id: number) {
    return this.http.get<User>(`${this.api}/${id}`);
  }

  create(user: { email: string; nickname: string; password: string; role: string }) {
    return this.http.post<User>(this.api, user);
  }

  update(id: number, data: { nickname?: string; role?: string; password?: string; isActive?: boolean }) {
    return this.http.put<User>(`${this.api}/${id}`, data);
  }
}
