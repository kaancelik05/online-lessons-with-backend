import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { APP_ENV } from '../config/app-environment.token';
import { CourseDetail, CourseProgress, CourseSummary, EnrollmentSummary } from './course.models';
import { Observable } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class CourseService {
  private readonly http = inject(HttpClient);
  private readonly env = inject(APP_ENV);
  private readonly baseUrl = `${this.env.apiUrl}/api/courses`;
  private readonly myCoursesUrl = `${this.env.apiUrl}/api/me/courses`;

  getCourses(): Observable<CourseSummary[]> {
    return this.http.get<CourseSummary[]>(this.baseUrl);
  }

  getCourse(courseId: string): Observable<CourseDetail> {
    return this.http.get<CourseDetail>(`${this.baseUrl}/${courseId}`);
  }

  getEnrolledCourses(): Observable<EnrollmentSummary[]> {
    return this.http.get<EnrollmentSummary[]>(this.myCoursesUrl);
  }

  enroll(courseId: string): Observable<CourseProgress> {
    return this.http.post<CourseProgress>(`${this.myCoursesUrl}/${courseId}/enroll`, {});
  }

  getCourseProgress(courseId: string): Observable<CourseProgress> {
    return this.http.get<CourseProgress>(`${this.myCoursesUrl}/${courseId}`);
  }

  updateLessonProgress(
    courseId: string,
    lessonId: string,
    payload: { isCompleted: boolean; score?: number | null },
  ): Observable<CourseProgress> {
    return this.http.post<CourseProgress>(`${this.myCoursesUrl}/${courseId}/lessons/${lessonId}/progress`, payload);
  }
}
