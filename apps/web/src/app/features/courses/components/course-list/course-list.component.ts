import { CommonModule } from '@angular/common';
import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatButtonModule } from '@angular/material/button';
import { RouterModule } from '@angular/router';
import { CourseService } from '../../../../core/courses/course.service';
import { CourseSummary } from '../../../../core/courses/course.models';
import { NotificationService } from '../../../../core/ui/notification.service';
import { finalize, take } from 'rxjs';

@Component({
  selector: 'app-course-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule,
    RouterModule,
    MatIconModule,
    MatProgressSpinnerModule,
    MatButtonModule,
  ],
  templateUrl: './course-list.component.html',
  styleUrls: ['./course-list.component.scss'],
})
export class CourseListComponent {
  private readonly courseService = inject(CourseService);
  private readonly notifications = inject(NotificationService);

  readonly courses = signal<CourseSummary[] | null>(null);
  readonly loading = signal(false);
  readonly error = signal('');

  constructor() {
    this.loadCourses();
  }

  loadCourses(): void {
    this.loading.set(true);
    this.error.set('');

    this.courseService
      .getCourses()
      .pipe(
        take(1),
        finalize(() => this.loading.set(false)),
      )
      .subscribe({
        next: (result) => {
          this.courses.set(result);
        },
        error: (error) => {
          console.error('Failed to load courses', error);
          this.error.set('Kurs listesi yüklenemedi. Lütfen daha sonra tekrar deneyin.');
          this.courses.set(null);
          this.notifications.error('Kurs listesi yüklenemedi. Tekrar deneyin.');
        },
      });
  }
}
