import { Injectable, inject } from '@angular/core';
import { MatSnackBar } from '@angular/material/snack-bar';

@Injectable({ providedIn: 'root' })
export class NotificationService {
  private readonly snackBar = inject(MatSnackBar);

  error(message: string, action = 'Kapat'): void {
    this.snackBar.open(message, action, {
      duration: 5000,
      panelClass: ['app-snackbar', 'app-snackbar--error'],
    });
  }

  info(message: string, action = 'Tamam'): void {
    this.snackBar.open(message, action, {
      duration: 4000,
      panelClass: ['app-snackbar'],
    });
  }
}
