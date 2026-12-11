// La API envía los enums como número
export enum TicketStatus {
  Open = 1,
  InProgress = 2,
  Resolved = 3,
  Closed = 4,
}

export enum TicketPriority {
  Low = 1,
  Medium = 2,
  High = 3,
  Critical = 4,
}

export interface Ticket {
  id: number;
  title: string;
  description: string;
  priority: TicketPriority;
  status: TicketStatus;
  createdAt: string;
  updatedAt: string | null;
  createdBy: string;
}

export interface TicketComment {
  id: number;
  ticketId: number;
  text: string;
  createdAt: string;
  createdBy: string;
}

export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}

export interface TicketFilters {
  q: string;
  status: TicketStatus | null;
  priority: TicketPriority | null;
  page: number;
  pageSize: number;
}

export interface NewTicket {
  title: string;
  description: string;
  priority: TicketPriority;
}

export const STATUSES = [
  { value: TicketStatus.Open, label: 'Abierto', css: 'text-bg-primary' },
  { value: TicketStatus.InProgress, label: 'En progreso', css: 'text-bg-warning' },
  { value: TicketStatus.Resolved, label: 'Resuelto', css: 'text-bg-success' },
  { value: TicketStatus.Closed, label: 'Cerrado', css: 'text-bg-secondary' },
];

export const PRIORITIES = [
  { value: TicketPriority.Low, label: 'Baja', css: 'text-bg-secondary' },
  { value: TicketPriority.Medium, label: 'Media', css: 'text-bg-info' },
  { value: TicketPriority.High, label: 'Alta', css: 'text-bg-warning' },
  { value: TicketPriority.Critical, label: 'Crítica', css: 'text-bg-danger' },
];
