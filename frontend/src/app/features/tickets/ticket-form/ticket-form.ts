import { Component, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ApiError } from '../../../core/models/api-error.model';
import { PRIORITIES, TicketPriority } from '../../../core/models/ticket.model';
import { TicketsService } from '../../../core/services/tickets.service';
import { AlertMessage } from '../../../shared/alert-message/alert-message';
import { FieldError } from '../../../shared/field-error/field-error';

@Component({
  selector: 'app-ticket-form',
  imports: [ReactiveFormsModule, RouterLink, AlertMessage, FieldError],
  templateUrl: './ticket-form.html',
})
export class TicketForm {
  private ticketsService = inject(TicketsService);
  private router = inject(Router);

  priorities = PRIORITIES;

  // Mismos límites que valida la API
  form = new FormGroup({
    title: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.minLength(5), Validators.maxLength(120)],
    }),
    description: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.minLength(10), Validators.maxLength(2000)],
    }),
    priority: new FormControl(TicketPriority.Medium, { nonNullable: true }),
  });

  saving = signal(false);
  error = signal('');

  submit() {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.saving.set(true);
    this.error.set('');

    this.ticketsService.create(this.form.getRawValue()).subscribe({
      next: (ticket) => this.router.navigate(['/tickets', ticket.id]),
      error: (err: ApiError) => {
        this.error.set(err.message);
        this.saving.set(false);
      },
    });
  }
}
