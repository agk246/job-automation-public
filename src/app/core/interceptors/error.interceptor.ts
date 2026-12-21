import { HttpInterceptorFn, HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { AuthService } from '../services/auth.service';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const router = inject(Router);
  const authService = inject(AuthService);

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      // Skip 401 handling for auth endpoints — let the component handle it
      const isAuthEndpoint = req.url.includes('/auth/');

      switch (error.status) {
        case 401:
          if (!isAuthEndpoint) {
            authService.clearToken();
            router.navigate(['/auth/login']);
          }
          break;
        case 403:
          router.navigate(['/forbidden']);
          break;
        case 0:
          // Network / API unreachable — let component show message
          break;
        case 500:
          console.error('Server error:', error.message);
          break;
      }
      return throwError(() => error);
    }),
  );
};
