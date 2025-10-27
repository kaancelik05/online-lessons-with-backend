import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-auth-shell',
  standalone: true,
  imports: [RouterOutlet],
  template: `
    <div class="auth-shell">
      <div class="auth-shell__card">
        <header class="auth-shell__header">
          <span class="badge">Hoş geldin</span>
          <h1 class="auth-shell__title">Giriş yap</h1>
          <p class="auth-shell__subtitle">
            Tek bir üyelikle onlarca dilde uzman eğitmenlere ve interaktif derslere ulaş.
          </p>
        </header>
        <router-outlet></router-outlet>
      </div>
    </div>
  `,
  styleUrls: ['./auth-shell.component.scss'],
})
export class AuthShellComponent {}
