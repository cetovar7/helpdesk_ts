import { Component } from '@angular/core';

@Component({
  selector: 'app-spinner',
  template: `
    <div class="text-center py-5">
      <div class="spinner-border text-primary" role="status">
        <span class="visually-hidden">Cargando...</span>
      </div>
    </div>
  `,
})
export class Spinner {}
