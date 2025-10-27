import { TestBed } from '@angular/core/testing';
import { DashboardComponent } from './dashboard.component';
import { CourseService } from '../../core/courses/course.service';
import { NotificationService } from '../../core/ui/notification.service';
import { of, throwError } from 'rxjs';
import type { EnrollmentSummary } from '../../core/courses/course.models';

describe('DashboardComponent', () => {
  let courseService: jasmine.SpyObj<CourseService>;
  let notifications: jasmine.SpyObj<NotificationService>;

  beforeEach(() => {
    courseService = jasmine.createSpyObj<CourseService>('CourseService', ['getEnrolledCourses']);
    notifications = jasmine.createSpyObj<NotificationService>('NotificationService', ['error']);

    TestBed.configureTestingModule({
      imports: [DashboardComponent],
      providers: [
        { provide: CourseService, useValue: courseService },
        { provide: NotificationService, useValue: notifications },
      ],
    });
  });

  function createComponent(): DashboardComponent {
    const fixture = TestBed.createComponent(DashboardComponent);
    fixture.detectChanges();
    return fixture.componentInstance;
  }

  it('should load enrollments on init and update state', () => {
    const enrollments: EnrollmentSummary[] = [
      {
        courseId: '1',
        title: 'Angular Başlangıç',
        instructorName: 'Jane Doe',
        completedLessons: 5,
        totalLessons: 10,
        progressPercentage: 50,
        enrolledAtUtc: '2024-01-01T00:00:00Z',
        updatedAtUtc: null,
      },
    ];

    courseService.getEnrolledCourses.and.returnValue(of(enrollments));

    const component = createComponent();

    expect(component.loading()).toBeFalse();
    expect(component.error()).toBe('');
    expect(component.enrollments()).toEqual(enrollments);
    expect(courseService.getEnrolledCourses).toHaveBeenCalledTimes(1);
  });

  it('should handle errors and notify user', () => {
    courseService.getEnrolledCourses.and.returnValue(throwError(() => new Error('Network')));

    const component = createComponent();

    expect(component.loading()).toBeFalse();
    expect(component.enrollments()).toBeNull();
    expect(component.error()).toContain('Kayıtlı kurslar getirilemedi');
    expect(notifications.error).toHaveBeenCalledWith('Kayıtlı kurslar getirilemedi. Tekrar deneyin.');
  });
});
