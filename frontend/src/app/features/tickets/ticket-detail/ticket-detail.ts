import { DatePipe } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';
import { ApiError } from '../../../core/models/api-error.model';
import { STATUSES, Ticket, TicketComment } from '../../../core/models/ticket.model';
import { TicketsService } from '../../../core/services/tickets.service';
import { AlertMessage } from '../../../shared/alert-message/alert-message';
import { FieldError } from '../../../shared/field-error/field-error';
import { PriorityBadge } from '../../../shared/priority-badge/priority-badge';
import { Spinner } from '../../../shared/spinner/spinner';
import { StatusBadge } from '../../../shared/status-badge/status-badge';

@Component({
  selector: 'app-ticket-detail',
  imports: [
    ReactiveFormsModule,
    RouterLink,
    DatePipe,
    AlertMessage,
    FieldError,
    PriorityBadge,
    Spinner,
    StatusBadge,
  ],
  templateUrl: './ticket-detail.html',
})
export class TicketDetail {
  private ticketsService = inject(TicketsService);
  private id = Number(inject(ActivatedRoute).snapshot.paramMap.get('id'));

  ticket = signal<Ticket | null>(null);
  comments = signal<TicketComment[]>([]);
  loading = signal(true);
  error = signal('');
  changingStatus = signal(false);
  savingComment = signal(false);
  actionError = signal('');

  commentForm = new FormGroup({
    text: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.minLength(2), Validators.maxLength(1000)],
    }),
  });

  // El flujo es lineal (1, 2, 3, 4), así que el siguiente estado es el valor + 1
  nextStatus = computed(() => {
    const ticket = this.ticket();
    return ticket ? STATUSES.find((s) => s.value === ticket.status + 1) : undefined;
  });

  constructor() {
    forkJoin({
      ticket: this.ticketsService.getById(this.id),
      comments: this.ticketsService.getComments(this.id),
    }).subscribe({
      next: ({ ticket, comments }) => {
        this.ticket.set(ticket);
        this.comments.set(comments);
        this.loading.set(false);
      },
      error: (err: ApiError) => {
        this.error.set(err.message);
        this.loading.set(false);
      },
    });
  }

  advanceStatus() {
    const next = this.nextStatus();
    if (!next) {
      return;
    }

    this.changingStatus.set(true);
    this.actionError.set('');

    this.ticketsService.changeStatus(this.id, next.value).subscribe({
      next: (ticket) => {
        this.ticket.set(ticket);
        this.changingStatus.set(false);
      },
      error: (err: ApiError) => {
        this.actionError.set(err.message);
        this.changingStatus.set(false);
      },
    });
  }

  addComment() {
    if (this.commentForm.invalid) {
      this.commentForm.markAllAsTouched();
      return;
    }

    this.savingComment.set(true);
    this.actionError.set('');

    this.ticketsService.addComment(this.id, this.commentForm.getRawValue().text).subscribe({
      next: (comment) => {
        this.comments.update((list) => [...list, comment]);
        this.commentForm.reset();
        this.savingComment.set(false);
      },
      error: (err: ApiError) => {
        this.actionError.set(err.message);
        this.savingComment.set(false);
      },
    });
  }
}
