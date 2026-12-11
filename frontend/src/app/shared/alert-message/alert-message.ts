import { Component, input } from '@angular/core';

@Component({
  selector: 'app-alert-message',
  template: `<div [class]="'alert alert-' + type()" role="alert">{{ message() }}</div>`,
})

export class AlertMessage {
  message = input.required<string>();
  type = input<'danger' | 'success' | 'warning'>('danger');
}
