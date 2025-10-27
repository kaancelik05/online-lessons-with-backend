import { TestBed } from '@angular/core/testing';
import { CourseDetailComponent } from './course-detail.component';
import { ActivatedRoute, convertToParamMap } from '@angular/router';
import { BehaviorSubject, of, throwError } from 'rxjs';
import { CourseService } from '../../../../core/courses/course.service';
import { NotificationService } from '../../../../core/ui/notification.service';
import type { CourseDetail, CourseProgress } from '../../../../core/courses/course.models';

describe('CourseDetailComponent', () => {
  let courseService: jasmine.SpyObj<CourseService>;
  let notifications: jasmine.SpyObj<NotificationService>;
  let paramMap$: BehaviorSubject<ReturnType<typeof convertToParamMap>>;
  let routeStub: Partial<ActivatedRoute>;

  const createCourse = (): CourseDetail => ({
    id: 'course-1',
    title: 'Angular Uzmanlığı',
    description: 'Test course',
    instructorName: 'Jane Doe',
    difficulty: 'Intermediate',
    durationMinutes: 240,
    modules: [
      {
        id: 'module-1',
        name: 'Başlangıç',
        order: 1,
        lessons: [
          {
            id: 'lesson-1',
            title: 'Giriş',
            order: 1,
            durationMinutes: 30,
          },
        ],
      },
    ],
  });

  const createProgress = (completed = false): CourseProgress => ({
    courseId: 'course-1',
    title: 'Angular Uzmanlığı',
    description: 'Test course',
    instructorName: 'Jane Doe',
    difficulty: 'Intermediate',
    durationMinutes: 240,
    modules: [
      {
        moduleId: 'module-1',
        name: 'Başlangıç',
        order: 1,
        lessons: [
          {
            lessonId: 'lesson-1',
            title: 'Giriş',
            order: 1,
            durationMinutes: 30,
            isCompleted: completed,
            score: null,
            completedAtUtc: null,
          },
        ],
      },
    ],
    completedLessons: completed ? 1 : 0,
    totalLessons: 1,
    progressPercentage: completed ? 100 : 0,
    enrolledAtUtc: '2024-01-01T00:00:00Z',
    updatedAtUtc: null,
  });

  beforeEach(() => {
    courseService = jasmine.createSpyObj<CourseService>('CourseService', [
      'getCourse',
      'getCourseProgress',
      'enroll',
      'updateLessonProgress',
    ]);
    notifications = jasmine.createSpyObj<NotificationService>('NotificationService', ['error']);

    paramMap$ = new BehaviorSubject(convertToParamMap({ courseId: 'course-1' }));
    routeStub = {
      paramMap: paramMap$.asObservable(),
      snapshot: {
        paramMap: paramMap$.value,
      },
    };

    TestBed.configureTestingModule({
      imports: [CourseDetailComponent],
      providers: [
        { provide: ActivatedRoute, useValue: routeStub },
        { provide: CourseService, useValue: courseService },
        { provide: NotificationService, useValue: notifications },
      ],
    });
  });

  function createComponent(): CourseDetailComponent {
    const fixture = TestBed.createComponent(CourseDetailComponent);
    fixture.detectChanges();
    return fixture.componentInstance;
  }

  it('should load course and progress on init', () => {
    const course = createCourse();
    const progress = createProgress();
    courseService.getCourse.and.returnValue(of(course));
    courseService.getCourseProgress.and.returnValue(of(progress));

    const component = createComponent();

    expect(courseService.getCourse).toHaveBeenCalledWith('course-1');
    expect(courseService.getCourseProgress).toHaveBeenCalledWith('course-1');
    expect(component.loadingCourse()).toBeFalse();
    expect(component.loadingProgress()).toBeFalse();
    expect(component.course()).toEqual(course);
    expect(component.progress()).toEqual(progress);
    expect(component.error()).toBe('');
    expect(component.progressError()).toBe('');
  });

  it('should set error state when course load fails', () => {
    const progress = createProgress();
    courseService.getCourse.and.returnValue(throwError(() => new Error('fail')));
    courseService.getCourseProgress.and.returnValue(of(progress));

    const component = createComponent();

    expect(component.course()).toBeNull();
    expect(component.loadingCourse()).toBeFalse();
    expect(component.error()).toContain('Kurs bilgisi yüklenemedi');
    expect(notifications.error).toHaveBeenCalledWith('Kurs bilgisi yüklenemedi. Tekrar deneyin.');
  });

  it('should retry loading course and progress when retryCourse is called', () => {
    const course = createCourse();
    const progress = createProgress();

    const courseResponses = [
      throwError(() => new Error('first attempt')),
      of(course),
    ];

    const progressResponses = [
      throwError(() => new Error('first attempt')),
      of(progress),
    ];

    courseService.getCourse.and.callFake(() => courseResponses.shift()!);
    courseService.getCourseProgress.and.callFake(() => progressResponses.shift()!);

    const component = createComponent();

    expect(component.course()).toBeNull();
    expect(component.error()).toContain('Kurs bilgisi yüklenemedi');

    component.retryCourse();

    expect(courseService.getCourse).toHaveBeenCalledTimes(2);
    expect(courseService.getCourseProgress).toHaveBeenCalledTimes(2);
    expect(component.course()).toEqual(course);
    expect(component.progress()).toEqual(progress);
    expect(component.error()).toBe('');
    expect(component.progressError()).toBe('');
  });

  it('should enroll user and update progress', () => {
    const course = createCourse();
    const progressBefore = createProgress(false);
    const progressAfter = createProgress(true);

    courseService.getCourse.and.returnValue(of(course));
    courseService.getCourseProgress.and.returnValue(of(progressBefore));
    courseService.enroll.and.returnValue(of(progressAfter));

    const component = createComponent();

    component.enroll();

    expect(courseService.enroll).toHaveBeenCalledWith('course-1');
    expect(component.enrollInFlight()).toBeFalse();
    expect(component.progress()).toEqual(progressAfter);
    expect(component.progressError()).toBe('');
  });

  it('should update lesson progress and clear pending state', () => {
    const course = createCourse();
    const progressBefore = createProgress(false);
    const progressAfter = createProgress(true);

    courseService.getCourse.and.returnValue(of(course));
    courseService.getCourseProgress.and.returnValue(of(progressBefore));
    courseService.updateLessonProgress.and.returnValue(of(progressAfter));

    const component = createComponent();

    component.toggleLessonCompletion('lesson-1', true);

    expect(courseService.updateLessonProgress).toHaveBeenCalledWith('course-1', 'lesson-1', { isCompleted: true });
    expect(component.lessonUpdates()).toEqual({});
    expect(component.getLessonUpdating('lesson-1')).toBeFalse();
    expect(component.progress()).toEqual(progressAfter);
    expect(component.getLessonError('lesson-1')).toBeUndefined();
    expect(component.progressError()).toBe('');
  });
});
