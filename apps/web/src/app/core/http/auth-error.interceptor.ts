import type { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { AuthStore } from '../auth/auth.store';

export const authErrorInterceptor: HttpInterceptorFn = (req, next) => {
  const router = inject(Router);
  const authStore = inject(AuthStore);

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      if (error.status === 401) {
        authStore.clear();
        const redirectUrl = router.url === '/auth/login' ? undefined : router.url;
        void router.navigate(['/auth/login'], {
          queryParams: redirectUrl ? { redirectUrl } : undefined,
        });
      }

      return throwError(() => error);
    })
  );
};
