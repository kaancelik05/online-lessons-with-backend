import { TestBed } from '@angular/core/testing';
import { AuthShellComponent } from './auth-shell.component';
import { RouterTestingModule } from '@angular/router/testing';

describe('AuthShellComponent', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [AuthShellComponent, RouterTestingModule],
    });
  });

  it('should render auth shell layout with title and subtitle', () => {
    const fixture = TestBed.createComponent(AuthShellComponent);
    fixture.detectChanges();

    const native = fixture.nativeElement as HTMLElement;
    expect(native.querySelector('.auth-shell__title')?.textContent).toContain('Giriş yap');
    expect(native.querySelector('.auth-shell__subtitle')?.textContent).toContain('Tek bir üyelikle');
    expect(native.querySelector('router-outlet')).not.toBeNull();
  });
});
