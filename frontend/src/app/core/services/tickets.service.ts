import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { NewTicket, PagedResult, Ticket, TicketComment, TicketFilters, TicketStatus } from '../models/ticket.model';

@Injectable({ providedIn: 'root' })
export class TicketsService {
  private http = inject(HttpClient);

  getAll(filters: TicketFilters): Observable<PagedResult<Ticket>> {
    let params = new HttpParams().set('page', filters.page).set('pageSize', filters.pageSize);

    if (filters.status) {
      params = params.set('status', filters.status);
    }
    if (filters.priority) {
      params = params.set('priority', filters.priority);
    }
    if (filters.q.trim()) {
      params = params.set('q', filters.q.trim());
    }

    return this.http.get<PagedResult<Ticket>>(`${environment.apiUrl}/tickets`, { params });
  }

  getById(id: number): Observable<Ticket> {
    return this.http.get<Ticket>(`${environment.apiUrl}/tickets/${id}`);
  }

  create(ticket: NewTicket): Observable<Ticket> {
    return this.http.post<Ticket>(`${environment.apiUrl}/tickets`, ticket);
  }

  changeStatus(id: number, status: TicketStatus): Observable<Ticket> {
    return this.http.patch<Ticket>(`${environment.apiUrl}/tickets/${id}/status`, { status });
  }

  getComments(ticketId: number): Observable<TicketComment[]> {
    return this.http.get<TicketComment[]>(`${environment.apiUrl}/tickets/${ticketId}/comments`);
  }

  addComment(ticketId: number, text: string): Observable<TicketComment> {
    return this.http.post<TicketComment>(`${environment.apiUrl}/tickets/${ticketId}/comments`, { text });
  }
}
