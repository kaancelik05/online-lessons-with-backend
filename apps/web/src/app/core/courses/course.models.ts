export interface CourseSummary {
  id: string;
  title: string;
  instructorName: string;
  difficulty: string;
  durationMinutes: number;
  moduleCount: number;
  lessonCount: number;
}

export interface Lesson {
  id: string;
  title: string;
  order: number;
  durationMinutes: number;
}

export interface CourseModule {
  id: string;
  name: string;
  order: number;
  lessons: Lesson[];
}

export interface CourseDetail {
  id: string;
  title: string;
  description: string;
  instructorName: string;
  difficulty: string;
  durationMinutes: number;
  modules: CourseModule[];
}

export interface EnrollmentSummary {
  courseId: string;
  title: string;
  instructorName: string;
  completedLessons: number;
  totalLessons: number;
  progressPercentage: number;
  enrolledAtUtc: string;
  updatedAtUtc: string | null;
}

export interface LessonProgress {
  lessonId: string;
  title: string;
  order: number;
  durationMinutes: number;
  isCompleted: boolean;
  score: number | null;
  completedAtUtc: string | null;
}

export interface CourseProgressModule {
  moduleId: string;
  name: string;
  order: number;
  lessons: LessonProgress[];
}

export interface CourseProgress {
  courseId: string;
  title: string;
  description: string;
  instructorName: string;
  difficulty: string;
  durationMinutes: number;
  modules: CourseProgressModule[];
  completedLessons: number;
  totalLessons: number;
  progressPercentage: number;
  enrolledAtUtc: string;
  updatedAtUtc: string | null;
}
