import type { ApplicationConfig } from '@angular/core';
import {
  provideBrowserGlobalErrorListeners,
  provideZoneChangeDetection,
} from '@angular/core';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { provideRouter } from '@angular/router';
import { provideAnimations } from '@angular/platform-browser/animations';
import { appRoutes } from './app.routes';
import { authTokenInterceptor } from './core/http/auth-token.interceptor';
import { authErrorInterceptor } from './core/http/auth-error.interceptor';
import { APP_ENV } from './core/config/app-environment.token';
import { environment } from '../environments/environment';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideZoneChangeDetection({ eventCoalescing: true }),
    { provide: APP_ENV, useValue: environment },
    provideHttpClient(withInterceptors([authTokenInterceptor, authErrorInterceptor])),
    provideAnimations(),
    provideRouter(appRoutes),
  ],
};
