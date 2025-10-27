import type { Route } from '@angular/router';

export const coursesRoutes: Route[] = [
  {
    path: '',
    loadComponent: () =>
      import('./components/course-list/course-list.component').then((m) => m.CourseListComponent),
  },
  {
    path: ':courseId',
    loadComponent: () =>
      import('./components/course-detail/course-detail.component').then((m) => m.CourseDetailComponent),
  },
];
