import { Routes } from '@angular/router';
import { TicketDetail } from './ticket-detail/ticket-detail';
import { TicketForm } from './ticket-form/ticket-form';
import { TicketList } from './ticket-list/ticket-list';

export const TICKETS_ROUTES: Routes = [
  { path: '', component: TicketList },
  { path: 'nuevo', component: TicketForm },
  { path: ':id', component: TicketDetail },
];
