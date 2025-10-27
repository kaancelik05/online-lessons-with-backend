import { CommonModule } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, effect, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { MatExpansionModule } from '@angular/material/expansion';
import { MatIconModule } from '@angular/material/icon';
import { MatListModule } from '@angular/material/list';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatButtonModule } from '@angular/material/button';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { CourseService } from '../../../../core/courses/course.service';
import { CourseDetail, CourseProgress, CourseProgressModule } from '../../../../core/courses/course.models';
import { NotificationService } from '../../../../core/ui/notification.service';
import { toSignal } from '@angular/core/rxjs-interop';
import { catchError, finalize, of, take } from 'rxjs';
import { HttpErrorResponse } from '@angular/common/http';

@Component({
  selector: 'app-course-detail',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    CommonModule,
    RouterModule,
    MatExpansionModule,
    MatIconModule,
    MatListModule,
    MatProgressSpinnerModule,
    MatProgressBarModule,
    MatButtonModule,
    MatCheckboxModule,
  ],
  templateUrl: './course-detail.component.html',
  styleUrls: ['./course-detail.component.scss'],
})
export class CourseDetailComponent {
  private readonly route = inject(ActivatedRoute);
  private readonly courseService = inject(CourseService);
  private readonly notifications = inject(NotificationService);
  private readonly paramMap = toSignal(this.route.paramMap, { initialValue: this.route.snapshot.paramMap });

  readonly course = signal<CourseDetail | null>(null);
  readonly progress = signal<CourseProgress | null>(null);
  readonly loadingCourse = signal(true);
  readonly loadingProgress = signal(false);
  readonly enrollInFlight = signal(false);
  readonly error = signal('');
  readonly progressError = signal('');
  readonly lessonUpdates = signal<Record<string, boolean>>({});
  readonly lessonErrors = signal<Record<string, string>>({});

  readonly courseId = computed(() => this.paramMap()?.get('courseId'));
  private courseRequestId = 0;
  private progressRequestId = 0;

  constructor() {
    effect(
      () => {
        const id = this.courseId();

        this.resetState();

        if (!id) {
          this.error.set('Kurs bulunamadı.');
          this.loadingCourse.set(false);
          return;
        }

        const courseId = id as string;
        this.loadCourse(courseId);
        this.loadProgress(courseId);
      },
      { allowSignalWrites: true },
    );
  }

  getLessonUpdating(lessonId: string): boolean {
    return this.lessonUpdates()[lessonId] ?? false;
  }

  completedLessons(module: CourseProgressModule): number {
    return module.lessons.filter((lesson) => lesson.isCompleted).length;
  }

  getLessonError(lessonId: string): string | undefined {
    return this.lessonErrors()[lessonId];
  }

  retryCourse(): void {
    const id = this.courseId();
    if (!id) {
      return;
    }

    this.loadCourse(id);
    this.loadProgress(id);
  }

  retryProgress(): void {
    const id = this.courseId();
    if (!id) {
      return;
    }

    this.loadProgress(id);
  }

  enroll(): void {
    const id = this.courseId();

    if (!id || this.enrollInFlight()) {
      return;
    }

    this.enrollInFlight.set(true);
    this.progressError.set('');

    this.courseService
      .enroll(id)
      .pipe(
        take(1),
        finalize(() => this.enrollInFlight.set(false)),
      )
      .subscribe({
        next: (updated) => this.progress.set(updated),
        error: (error) => {
          console.error('Enroll failed', error);
          this.progressError.set('Kursa kayıt olurken bir sorun oluştu. Lütfen tekrar deneyin.');
          this.notifications.error('Kursa kayıt olurken bir sorun oluştu.');
        },
      });
  }

  toggleLessonCompletion(lessonId: string, isCompleted: boolean): void {
    const id = this.courseId();

    if (!id) {
      return;
    }

    const current = { ...this.lessonUpdates() };
    current[lessonId] = true;
    this.lessonUpdates.set(current);
    this.progressError.set('');
    this.clearLessonError(lessonId);

    this.courseService
      .updateLessonProgress(id, lessonId, { isCompleted })
      .pipe(
        take(1),
        finalize(() => {
          const latest = { ...this.lessonUpdates() };
          delete latest[lessonId];
          this.lessonUpdates.set(latest);
        }),
      )
      .subscribe({
        next: (updated) => this.progress.set(updated),
        error: (error) => {
          console.error('Progress update failed', error);
          this.progressError.set('İlerleme güncellenemedi. İnternet bağlantınızı kontrol edip tekrar deneyin.');
          this.notifications.error('Ders ilerlemesi güncellenemedi.');
          this.setLessonError(lessonId, 'Ders güncellenemedi. Lütfen tekrar deneyin.');
        },
      });
  }

  private resetState(): void {
    this.course.set(null);
    this.progress.set(null);
    this.loadingCourse.set(true);
    this.loadingProgress.set(false);
    this.enrollInFlight.set(false);
    this.error.set('');
    this.progressError.set('');
    this.lessonUpdates.set({});
    this.lessonErrors.set({});
  }

  private loadCourse(courseId: string): void {
    const requestId = ++this.courseRequestId;
    this.loadingCourse.set(true);
    this.error.set('');
    this.course.set(null);

    this.courseService
      .getCourse(courseId)
      .pipe(
        take(1),
        catchError((error) => {
          if (requestId !== this.courseRequestId) {
            return of<CourseDetail | null>(null);
          }

          console.error('Failed to load course', error);
          this.error.set('Kurs bilgisi yüklenemedi. Daha sonra tekrar deneyin.');
          this.notifications.error('Kurs bilgisi yüklenemedi. Tekrar deneyin.');
          return of<CourseDetail | null>(null);
        }),
        finalize(() => {
          if (requestId === this.courseRequestId) {
            this.loadingCourse.set(false);
          }
        }),
      )
      .subscribe((course: CourseDetail | null) => {
        if (requestId !== this.courseRequestId || !course) {
          return;
        }

        this.course.set(course);
      });
  }

  private loadProgress(courseId: string): void {
    const requestId = ++this.progressRequestId;
    this.loadingProgress.set(true);
    this.progressError.set('');
    this.progress.set(null);
    this.lessonErrors.set({});

    this.courseService
      .getCourseProgress(courseId)
      .pipe(
        take(1),
        catchError((error: unknown) => {
          if (requestId !== this.progressRequestId) {
            return of<CourseProgress | null>(null);
          }

          if (error instanceof HttpErrorResponse && error.status === 404) {
            return of<CourseProgress | null>(null);
          }

          console.error('Failed to load progress', error);
          this.progressError.set('İlerleme bilgisi alınamadı.');
          this.notifications.error('İlerleme bilgisi alınamadı.');
          return of<CourseProgress | null>(null);
        }),
        finalize(() => {
          if (requestId === this.progressRequestId) {
            this.loadingProgress.set(false);
          }
        }),
      )
      .subscribe((result: CourseProgress | null) => {
        if (requestId !== this.progressRequestId || !result) {
          return;
        }

        this.progress.set(result);
        this.lessonErrors.set({});
      });
  }

  private setLessonError(lessonId: string, message: string): void {
    const next = { ...this.lessonErrors() };
    next[lessonId] = message;
    this.lessonErrors.set(next);
  }

  private clearLessonError(lessonId: string): void {
    if (!this.lessonErrors()[lessonId]) {
      return;
    }

    const next = { ...this.lessonErrors() };
    delete next[lessonId];
    this.lessonErrors.set(next);
  }
}
