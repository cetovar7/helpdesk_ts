import { DatePipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatTableModule } from '@angular/material/table';
import { Router, RouterLink } from '@angular/router';
import { catchError, debounceTime, of, Subject, switchMap, tap } from 'rxjs';
import { ApiError } from '../../../core/models/api-error.model';
import { PagedResult, Ticket, TicketPriority, TicketStatus } from '../../../core/models/ticket.model';
import { TicketsService } from '../../../core/services/tickets.service';
import { AlertMessage } from '../../../shared/alert-message/alert-message';
import { PriorityBadge } from '../../../shared/priority-badge/priority-badge';
import { Spinner } from '../../../shared/spinner/spinner';
import { StatusBadge } from '../../../shared/status-badge/status-badge';

@Component({
  selector: 'app-ticket-list',
  imports: [ReactiveFormsModule, RouterLink, DatePipe, AlertMessage, MatPaginatorModule, MatTableModule, PriorityBadge, Spinner, StatusBadge],
  templateUrl: './ticket-list.html',
})
export class TicketList {
  private ticketsService = inject(TicketsService);
  private router = inject(Router);

  columns = ['title', 'priority', 'status', 'createdAt'];
  pageSize = 10;

  filters = new FormGroup({
    q: new FormControl('', { nonNullable: true }),
    status: new FormControl<TicketStatus | null>(null),
    priority: new FormControl<TicketPriority | null>(null),
  });

  result = signal<PagedResult<Ticket> | null>(null);
  page = signal(1);
  loading = signal(true);
  error = signal('');

  timers = 400; // Tiempo de espera en milisegundos para el debounce

  private reload$ = new Subject<void>();

  constructor() {
    // switchMap cancela la petición anterior si el usuario cambia los filtros rápido
    this.reload$.pipe(tap(() => {
      this.loading.set(true);
      this.error.set('');
    }),
      switchMap(() =>
        this.ticketsService
          .getAll({ ...this.filters.getRawValue(), page: this.page(), pageSize: this.pageSize })
          .pipe(
            catchError((err: ApiError) => {
              this.error.set(err.message);
              return of(null);
            }),
          ),
      ),
      takeUntilDestroyed(),
    )
      .subscribe((result) => {
        this.result.set(result);
        this.loading.set(false);
      });

    // Espera un momento antes de buscar para no llamar a la API por cada tecla
    this.filters.valueChanges.pipe(debounceTime(this.timers), takeUntilDestroyed()).subscribe(() => {
      this.page.set(1);
      this.reload$.next();
    });

    this.reload$.next();
  }

  onPage(event: PageEvent) {
    this.page.set(event.pageIndex + 1);
    this.reload$.next();
  }

  open(ticket: Ticket) {
    this.router.navigate(['/tickets', ticket.id]);
  }
}
