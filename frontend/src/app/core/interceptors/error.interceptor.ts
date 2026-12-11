import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { ApiError } from '../models/api-error.model';
import { AuthService } from '../services/auth.service';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthService);

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      const isLogin = req.url.endsWith('/auth/login');

      // Token vencido o inválido: se cierra la sesión
      if (error.status === 401 && !isLogin) {
        auth.logout();
      }

      const apiError: ApiError = { status: error.status, message: getMessage(error, isLogin) };
      return throwError(() => apiError);
    }),
  );
};

// El backend responde con ProblemDetails (title, detail y errors en los 400)
function getMessage(error: HttpErrorResponse, isLogin: boolean): string {
  const problem = error.error;

  switch (error.status) {
    case 0:
      return 'No hay conexión con el servidor. Revisa que la API esté en línea.';
    case 400:
      if (problem?.errors) {
        return (Object.values(problem.errors) as string[][]).flat().join(' ');
      }
      return problem?.detail ?? 'Los datos enviados no son válidos.';
    case 401:
      return isLogin ? 'Email o contraseña incorrectos.' : 'Tu sesión venció. Inicia sesión de nuevo.';
    case 404:
      return problem?.detail ?? 'No se encontró lo que buscas.';
    case 500:
      return 'Ocurrió un error en el servidor. Intenta de nuevo más tarde.';
    default:
      return problem?.detail ?? 'Ocurrió un error inesperado.';
  }
}
