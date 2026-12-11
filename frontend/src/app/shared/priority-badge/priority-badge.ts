import { Component, computed, input } from '@angular/core';
import { PRIORITIES, TicketPriority } from '../../core/models/ticket.model';

@Component({
  selector: 'app-priority-badge',
  template: `<span class="badge" [class]="info()?.css">{{ info()?.label }}</span>`,
})
export class PriorityBadge {
  value = input.required<TicketPriority>();
  info = computed(() => PRIORITIES.find((p) => p.value === this.value()));
}
