import { TestBed } from '@angular/core/testing';
import { LoginComponent } from './login.component';
import { AuthService } from '../../../../core/auth/auth.service';
import { AuthStore } from '../../../../core/auth/auth.store';
import { ActivatedRoute, Router, convertToParamMap } from '@angular/router';
import { of, throwError } from 'rxjs';
import type { AuthResponse } from '../../../../core/auth/auth.models';

describe('LoginComponent', () => {
  let authService: jasmine.SpyObj<AuthService>;
  let authStore: jasmine.SpyObj<AuthStore>;
  let router: jasmine.SpyObj<Router>;
  let routeStub: Partial<ActivatedRoute>;

  beforeEach(() => {
    authService = jasmine.createSpyObj<AuthService>('AuthService', ['login']);
    authStore = jasmine.createSpyObj<AuthStore>('AuthStore', ['setSession']);
    router = jasmine.createSpyObj<Router>('Router', ['navigateByUrl']);
    router.navigateByUrl.and.resolveTo(true);

    routeStub = {
      snapshot: {
        queryParamMap: convertToParamMap({}),
      },
    };

    TestBed.configureTestingModule({
      imports: [LoginComponent],
      providers: [
        { provide: AuthService, useValue: authService },
        { provide: AuthStore, useValue: authStore },
        { provide: Router, useValue: router },
        { provide: ActivatedRoute, useValue: routeStub },
      ],
    });
  });

  function createComponent(): LoginComponent {
    const fixture = TestBed.createComponent(LoginComponent);
    fixture.detectChanges();
    return fixture.componentInstance;
  }

  it('should not submit when form is invalid', () => {
    const component = createComponent();

    component.form.controls.email.setValue('');
    component.form.controls.password.setValue('');

    component.submit();

    expect(authService.login).not.toHaveBeenCalled();
    expect(component.isSubmitting).toBeFalse();
  });

  it('should submit credentials and navigate to redirect url', () => {
    (routeStub.snapshot as any).queryParamMap = convertToParamMap({ redirectUrl: '/courses' });

    const component = createComponent();
    component.form.setValue({
      email: 'user@example.com',
      password: 'Secret123',
    });

    const response: AuthResponse = {
      userId: 'u1',
      email: 'user@example.com',
      displayName: 'Test User',
      accessToken: 'token',
    };

    authService.login.and.returnValue(of(response));

    component.submit();

    expect(component.isSubmitting).toBeFalse();
    expect(authService.login).toHaveBeenCalledWith({
      email: 'user@example.com',
      password: 'Secret123',
    });
    expect(authStore.setSession).toHaveBeenCalledWith(response);
    expect(router.navigateByUrl).toHaveBeenCalledWith('/courses');
    expect(component.errorMessage).toBe('');
  });

  it('should show an error message when login fails', () => {
    const component = createComponent();
    component.form.setValue({
      email: 'user@example.com',
      password: 'Wrong',
    });

    authService.login.and.returnValue(throwError(() => new Error('Invalid credentials')));

    component.submit();

    expect(component.isSubmitting).toBeFalse();
    expect(component.errorMessage).toContain('Giriş bilgilerinizi kontrol edin');
    expect(router.navigateByUrl).not.toHaveBeenCalled();
  });
});
