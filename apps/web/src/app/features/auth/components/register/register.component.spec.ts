import { TestBed } from '@angular/core/testing';
import { RegisterComponent } from './register.component';
import { AuthService } from '../../../../core/auth/auth.service';
import { AuthStore } from '../../../../core/auth/auth.store';
import { ActivatedRoute, Router, convertToParamMap } from '@angular/router';
import { of, throwError } from 'rxjs';
import type { AuthResponse } from '../../../../core/auth/auth.models';

describe('RegisterComponent', () => {
  let authService: jasmine.SpyObj<AuthService>;
  let authStore: jasmine.SpyObj<AuthStore>;
  let router: jasmine.SpyObj<Router>;
  let routeStub: Partial<ActivatedRoute>;

  beforeEach(() => {
    authService = jasmine.createSpyObj<AuthService>('AuthService', ['register']);
    authStore = jasmine.createSpyObj<AuthStore>('AuthStore', ['setSession']);
    router = jasmine.createSpyObj<Router>('Router', ['navigateByUrl']);
    router.navigateByUrl.and.resolveTo(true);

    routeStub = {
      snapshot: {
        queryParamMap: convertToParamMap({}),
      },
    };

    TestBed.configureTestingModule({
      imports: [RegisterComponent],
      providers: [
        { provide: AuthService, useValue: authService },
        { provide: AuthStore, useValue: authStore },
        { provide: Router, useValue: router },
        { provide: ActivatedRoute, useValue: routeStub },
      ],
    });
  });

  function createComponent(): RegisterComponent {
    const fixture = TestBed.createComponent(RegisterComponent);
    fixture.detectChanges();
    return fixture.componentInstance;
  }

  it('should block submission when passwords do not match', () => {
    const component = createComponent();

    component.form.setValue({
      displayName: 'Test User',
      email: 'user@example.com',
      password: 'Password123',
      confirmPassword: 'Mismatch',
    });

    component.submit();

    expect(authService.register).not.toHaveBeenCalled();
    expect(component.errorMessage).toBe('Şifreler eşleşmiyor.');
  });

  it('should submit registration data and navigate to redirect url', () => {
    (routeStub.snapshot as any).queryParamMap = convertToParamMap({ redirectUrl: '/dashboard' });

    const component = createComponent();
    component.form.setValue({
      displayName: 'Test User',
      email: 'user@example.com',
      password: 'Password123',
      confirmPassword: 'Password123',
    });

    const response: AuthResponse = {
      userId: 'u2',
      email: 'user@example.com',
      displayName: 'Test User',
      accessToken: 'token',
    };

    authService.register.and.returnValue(of(response));

    component.submit();

    expect(component.isSubmitting).toBeFalse();
    expect(component.errorMessage).toBe('');
    expect(authService.register).toHaveBeenCalledWith({
      displayName: 'Test User',
      email: 'user@example.com',
      password: 'Password123',
    });
    expect(authStore.setSession).toHaveBeenCalledWith(response);
    expect(router.navigateByUrl).toHaveBeenCalledWith('/dashboard');
  });

  it('should surface an error when registration fails', () => {
    const component = createComponent();
    component.form.setValue({
      displayName: 'Test User',
      email: 'user@example.com',
      password: 'Password123',
      confirmPassword: 'Password123',
    });

    authService.register.and.returnValue(throwError(() => new Error('fail')));

    component.submit();

    expect(component.isSubmitting).toBeFalse();
    expect(component.errorMessage).toContain('Kayıt işlemi tamamlanamadı');
    expect(router.navigateByUrl).not.toHaveBeenCalled();
  });
});
