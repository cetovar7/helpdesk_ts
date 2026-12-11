import { Component, computed, input } from '@angular/core';
import { STATUSES, TicketStatus } from '../../core/models/ticket.model';

@Component({
  selector: 'app-status-badge',
  template: `<span class="badge" [class]="info()?.css">{{ info()?.label }}</span>`,
})
export class StatusBadge {
  value = input.required<TicketStatus>();
  info = computed(() => STATUSES.find((s) => s.value === this.value()));
}
