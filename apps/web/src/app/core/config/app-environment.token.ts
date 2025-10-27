import { InjectionToken } from '@angular/core';

type AppEnvironment = {
  production: boolean;
  apiUrl: string;
};

export const APP_ENV = new InjectionToken<AppEnvironment>('APP_ENV');
