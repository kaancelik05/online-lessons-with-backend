import { TestBed } from '@angular/core/testing';
import { CourseListComponent } from './course-list.component';
import { CourseService } from '../../../../core/courses/course.service';
import { NotificationService } from '../../../../core/ui/notification.service';
import { of, throwError } from 'rxjs';
import type { CourseSummary } from '../../../../core/courses/course.models';

describe('CourseListComponent', () => {
  let courseService: jasmine.SpyObj<CourseService>;
  let notifications: jasmine.SpyObj<NotificationService>;

  beforeEach(() => {
    courseService = jasmine.createSpyObj<CourseService>('CourseService', ['getCourses']);
    notifications = jasmine.createSpyObj<NotificationService>('NotificationService', ['error']);

    TestBed.configureTestingModule({
      imports: [CourseListComponent],
      providers: [
        { provide: CourseService, useValue: courseService },
        { provide: NotificationService, useValue: notifications },
      ],
    });
  });

  function createComponent(): CourseListComponent {
    const fixture = TestBed.createComponent(CourseListComponent);
    fixture.detectChanges();
    return fixture.componentInstance;
  }

  it('should load courses on init and populate state', () => {
    const courses: CourseSummary[] = [
      {
        id: 'course-1',
        title: 'İleri Seviye İngilizce',
        instructorName: 'John Doe',
        difficulty: 'Advanced',
        durationMinutes: 120,
        moduleCount: 5,
        lessonCount: 24,
      },
    ];

    courseService.getCourses.and.returnValue(of(courses));

    const component = createComponent();

    expect(component.loading()).toBeFalse();
    expect(component.error()).toBe('');
    expect(component.courses()).toEqual(courses);
    expect(courseService.getCourses).toHaveBeenCalledTimes(1);
  });

  it('should handle errors when loading courses', () => {
    courseService.getCourses.and.returnValue(throwError(() => new Error('Server down')));

    const component = createComponent();

    expect(component.loading()).toBeFalse();
    expect(component.courses()).toBeNull();
    expect(component.error()).toContain('Kurs listesi yüklenemedi');
    expect(notifications.error).toHaveBeenCalledWith('Kurs listesi yüklenemedi. Tekrar deneyin.');
  });
});
