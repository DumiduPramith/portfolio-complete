import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, NEVER, throwError } from 'rxjs';
import { AuthCheckService } from '../services/auth-check.service';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthCheckService);
  const token = localStorage.getItem('token');
  if (!token || !req.url.startsWith('/api/')) {
    return next(req);
  }

  return next(
    req.clone({ setHeaders: { Authorization: `Bearer ${token}` } })
  ).pipe(
    catchError((error: HttpErrorResponse) => {
      if (error.status === 401 && req.url !== '/api/auth/login') {
        auth.logout();
        // the page that asked is being replaced by the login page
        return NEVER;
      }
      return throwError(() => error);
    })
  );
};
