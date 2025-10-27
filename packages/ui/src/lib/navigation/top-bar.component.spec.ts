import type { ComponentFixture } from '@angular/core/testing';
import { TestBed } from '@angular/core/testing';
import { TopBarComponent } from './top-bar.component';
import type { NavigationLink } from './top-bar.component';
import { RouterTestingModule } from '@angular/router/testing';
import { By } from '@angular/platform-browser';

describe('TopBarComponent', () => {
  let fixture: ComponentFixture<TopBarComponent>;
  let component: TopBarComponent;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TopBarComponent, RouterTestingModule],
    }).compileComponents();

    fixture = TestBed.createComponent(TopBarComponent);
    component = fixture.componentInstance;
  });

  it('should render brand title', () => {
    component.brand = 'Online Lessons';
    fixture.detectChanges();

    const brandEl: HTMLSpanElement | null = fixture.nativeElement.querySelector('.ol-top-bar__brand span');
    expect(brandEl?.textContent).toContain('Online Lessons');
  });

  it('should render navigation links', () => {
    const links: NavigationLink[] = [
      { label: 'Dashboard', routerLink: '/dashboard' },
      { label: 'Courses', routerLink: '/courses' },
    ];
    component.links = links;

    fixture.detectChanges();

    const renderedLinks = fixture.debugElement.queryAll(By.css('.ol-top-bar__links a'));
    expect(renderedLinks.length).toBe(links.length);
    expect(renderedLinks[0].nativeElement.textContent.trim()).toContain('Dashboard');
  });

  it('should toggle menu visibility when the menu button is clicked', () => {
    fixture.detectChanges();

    const header: HTMLElement | null = fixture.nativeElement.querySelector('header');
    const menuButton = fixture.debugElement.query(By.css('.ol-top-bar__menu'));

    if (!header || !menuButton) {
      fail('Required elements were not rendered');
      return;
    }

    expect(header.classList.contains('ol-top-bar--open')).toBeFalse();

    menuButton.triggerEventHandler('click', new Event('click'));
    fixture.detectChanges();

    expect(header.classList.contains('ol-top-bar--open')).toBeTrue();

    menuButton.triggerEventHandler('click', new Event('click'));
    fixture.detectChanges();

    expect(header.classList.contains('ol-top-bar--open')).toBeFalse();
  });

  it('should render login button when showLogin is true', () => {
    component.showLogin = true;
    component.loginLink = '/auth/login';

    fixture.detectChanges();

    const loginButton = fixture.debugElement.query(By.css('.ol-top-bar__actions button[mat-stroked-button]'));

    if (!loginButton) {
      fail('Login button was not rendered');
      return;
    }

    expect(loginButton.nativeElement.textContent).toContain('Giriş Yap');
  });

  it('should display user name when provided', () => {
    component.userName = 'Ada';

    fixture.detectChanges();

    const userNameEl = fixture.debugElement.query(By.css('.ol-top-bar__user span'));

    if (!userNameEl) {
      fail('User name element was not rendered');
      return;
    }

    expect(userNameEl.nativeElement.textContent).toContain('Ada');
  });

  it('should emit logout event when button clicked', () => {
    const spy = jasmine.createSpy('logout');
    component.showLogout = true;
    component.logout.subscribe(spy);

    fixture.detectChanges();

    const button = fixture.debugElement.query(By.css('button'));
    button.triggerEventHandler('click', new Event('click'));

    expect(spy).toHaveBeenCalledTimes(1);
  });

  it('should close the menu after logout click', () => {
    const spy = jasmine.createSpy('logout');
    component.showLogout = true;
    component.logout.subscribe(spy);

    fixture.detectChanges();

    const menuButton = fixture.debugElement.query(By.css('.ol-top-bar__menu'));
    menuButton.triggerEventHandler('click', new Event('click'));
    fixture.detectChanges();

    const header: HTMLElement | null = fixture.nativeElement.querySelector('header');
    if (!header) {
      fail('Header element was not rendered');
      return;
    }

    expect(header.classList.contains('ol-top-bar--open')).toBeTrue();

    const logoutButton = fixture.debugElement.query(By.css('.ol-top-bar__actions button[mat-stroked-button]'));
    if (!logoutButton) {
      fail('Logout button was not rendered');
      return;
    }

    logoutButton.triggerEventHandler('click', new Event('click'));
    fixture.detectChanges();

    expect(spy).toHaveBeenCalledTimes(1);
    expect(header.classList.contains('ol-top-bar--open')).toBeFalse();
  });
});
