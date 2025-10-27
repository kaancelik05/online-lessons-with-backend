import { ChangeDetectionStrategy, Component, computed, input, output, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { RouterLink, RouterLinkActive } from '@angular/router';

export type NavLinkVariant = 'text' | 'stroked' | 'flat';

export interface NavigationLink {
  label: string;
  routerLink: string;
  icon?: string;
  variant?: NavLinkVariant;
}

@Component({
  selector: 'ol-top-bar',
  standalone: true,
  imports: [CommonModule, MatToolbarModule, MatButtonModule, MatIconModule, RouterLink, RouterLinkActive],
  templateUrl: './top-bar.component.html',
  styleUrls: ['./top-bar.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class TopBarComponent {
  protected readonly menuOpen = signal(false);
  readonly brand = input('');
  readonly brandRouterLink = input<string | string[]>('/');
  readonly links = input<NavigationLink[]>([]);
  readonly userName = input<string | null | undefined>(undefined);
  readonly showLogout = input(false);
  readonly showLogin = input(false);
  readonly loginLink = input<string | string[]>('/auth/login');
  readonly logout = output<void>();
  readonly exactMatch = { exact: true } as const;
  protected readonly hasLinks = computed(() => this.links().length > 0);

  toggleMenu(): void {
    this.menuOpen.update((value) => !value);
  }

  handleLogoutClick(): void {
    this.menuOpen.set(false);
    this.logout.emit();
  }
}
