import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { Order } from '../models/models';

@Injectable({ providedIn: 'root' })
export class OrderService {
  private readonly api = `${environment.apiUrl}/orders`;

  constructor(private http: HttpClient) {}

  getActive() {
    return this.http.get<Order[]>(this.api);
  }

  getInactive() {
    return this.http.get<Order[]>(`${this.api}/inactive`);
  }

  getById(id: number) {
    return this.http.get<Order>(`${this.api}/${id}`);
  }

  create(order: { name: string; modelFileLink?: string; description?: string; totalItems: number; etaDate?: string }) {
    return this.http.post<Order>(this.api, order);
  }

  update(id: number, order: Partial<{ name: string; modelFileLink: string; description: string; totalItems: number; etaDate: string }>) {
    return this.http.put<Order>(`${this.api}/${id}`, order);
  }

  uploadScreenshot(id: number, file: File) {
    const formData = new FormData();
    formData.append('file', file);
    return this.http.post<{ path: string }>(`${this.api}/${id}/screenshot`, formData);
  }

  getScreenshotUrl(id: number): string {
    const token = localStorage.getItem('pt_token');
    return `${this.api}/${id}/screenshot?access_token=${token}`;
  }

  hide(id: number) {
    return this.http.put(`${this.api}/${id}/hide`, {});
  }

  restore(id: number) {
    return this.http.put(`${this.api}/${id}/restore`, {});
  }
}
