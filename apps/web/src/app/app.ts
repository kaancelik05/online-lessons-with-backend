import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink, RouterOutlet, NavigationEnd } from "@angular/router";
import { MatButtonModule } from '@angular/material/button';
import { MatSnackBarModule } from '@angular/material/snack-bar';
import { TopBarComponent, PageShellComponent, NavigationLink } from '@online-lessons/ui';
import { AuthStore } from './core/auth/auth.store';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, RouterOutlet, RouterLink, MatButtonModule, MatSnackBarModule, TopBarComponent, PageShellComponent],
  templateUrl: './app.html',
  styleUrl: './app.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AppComponent {
  private readonly router = inject(Router);
  private readonly authStore = inject(AuthStore);
  private readonly currentUrl = signal(this.router.url);

  readonly authState = this.authStore.snapshot;
  readonly showTopBar = computed(() => {
    const url = this.currentUrl();
    return !url.startsWith('/auth/login') && !url.startsWith('/auth/register');
  });

  readonly navLinks: NavigationLink[] = [
    { label: 'Anasayfa', routerLink: '/', icon: 'home' },
    { label: 'Kurslar', routerLink: '/courses', icon: 'library_books' },
    { label: 'Dashboard', routerLink: '/dashboard', icon: 'dashboard' },
  ];

  readonly publicNavLinks: NavigationLink[] = [
    { label: 'Anasayfa', routerLink: '/', icon: 'home' },
    { label: 'Kurslar', routerLink: '/courses', icon: 'library_books' }
  ];

  constructor() {
    this.router.events
      .pipe(takeUntilDestroyed())
      .subscribe((event) => {
        if (event instanceof NavigationEnd) {
          this.currentUrl.set(event.urlAfterRedirects);
        }
      });
  }

  async logout(): Promise<void> {
    this.authStore.clear();
    await this.router.navigate(['/auth/login']);
  }
}
