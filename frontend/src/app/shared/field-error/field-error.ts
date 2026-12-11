import { Component, input } from '@angular/core';
import { AbstractControl } from '@angular/forms';

@Component({
  selector: 'app-field-error',
  template: `
    @if (control().invalid && (control().touched || control().dirty)) {
      <div class="invalid-feedback d-block">{{ message() }}</div>
    }
  `,
})
export class FieldError {
  control = input.required<AbstractControl>();

  message(): string {
    const errors = this.control().errors;

    if (errors?.['required']) {
      return 'Este campo es obligatorio.';
    }
    if (errors?.['email']) {
      return 'Ingresa un email válido.';
    }
    if (errors?.['minlength']) {
      return `Debe tener al menos ${errors['minlength'].requiredLength} caracteres.`;
    }
    if (errors?.['maxlength']) {
      return `Debe tener como máximo ${errors['maxlength'].requiredLength} caracteres.`;
    }
    return 'El valor no es válido.';
  }
}
