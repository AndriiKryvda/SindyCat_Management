import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { Commitment } from '../models/models';

@Injectable({ providedIn: 'root' })
export class CommitmentService {
  private readonly api = `${environment.apiUrl}/commitments`;

  constructor(private http: HttpClient) {}

  create(orderId: number, itemsCommitted: number) {
    return this.http.post<Commitment>(`${this.api}/order/${orderId}`, { itemsCommitted });
  }

  update(id: number, data: { itemsCommitted?: number; itemsPrinted?: number; itemsSent?: number; trackingIds?: string }) {
    return this.http.put<Commitment>(`${this.api}/${id}`, data);
  }

  toggleArchive(id: number, isArchived: boolean) {
    return this.http.patch<Commitment>(`${this.api}/${id}/archive`, { isArchived });
  }

  getMine(archived?: boolean) {
    const params = archived !== undefined ? `?archived=${archived}` : '';
    return this.http.get<Commitment[]>(`${this.api}/mine${params}`);
  }
}
