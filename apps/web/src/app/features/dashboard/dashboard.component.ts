import { CommonModule } from '@angular/common';
import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { RouterModule } from '@angular/router';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { CourseService } from '../../core/courses/course.service';
import { EnrollmentSummary } from '../../core/courses/course.models';
import { NotificationService } from '../../core/ui/notification.service';
import { finalize, take } from 'rxjs';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CommonModule, RouterModule, MatProgressBarModule, MatProgressSpinnerModule, MatIconModule, MatButtonModule],
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.scss'],
})
export class DashboardComponent {
  private readonly courseService = inject(CourseService);
  private readonly notifications = inject(NotificationService);

  readonly enrollments = signal<EnrollmentSummary[] | null>(null);
  readonly loading = signal(false);
  readonly error = signal('');

  constructor() {
    this.loadEnrollments();
  }

  loadEnrollments(): void {
    this.loading.set(true);
    this.error.set('');

    this.courseService
      .getEnrolledCourses()
      .pipe(
        take(1),
        finalize(() => this.loading.set(false)),
      )
      .subscribe({
        next: (result) => {
          this.enrollments.set(result);
        },
        error: (error) => {
          console.error('Failed to load enrollments', error);
          this.error.set('Kayıtlı kurslar getirilemedi. Daha sonra tekrar deneyin.');
          this.enrollments.set(null);
          this.notifications.error('Kayıtlı kurslar getirilemedi. Tekrar deneyin.');
        },
      });
  }
}
