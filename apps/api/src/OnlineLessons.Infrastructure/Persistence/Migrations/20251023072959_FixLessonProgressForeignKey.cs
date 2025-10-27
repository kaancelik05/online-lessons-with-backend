using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnlineLessons.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class FixLessonProgressForeignKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_lesson_progress_course_enrollments_CourseEnrollmentId",
                table: "lesson_progress");

            migrationBuilder.DropIndex(
                name: "IX_lesson_progress_CourseEnrollmentId",
                table: "lesson_progress");

            migrationBuilder.DropColumn(
                name: "CourseEnrollmentId",
                table: "lesson_progress");

            migrationBuilder.CreateIndex(
                name: "IX_course_enrollments_CourseId",
                table: "course_enrollments",
                column: "CourseId");

            migrationBuilder.AddForeignKey(
                name: "FK_course_enrollments_courses_CourseId",
                table: "course_enrollments",
                column: "CourseId",
                principalTable: "courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_course_enrollments_courses_CourseId",
                table: "course_enrollments");

            migrationBuilder.DropIndex(
                name: "IX_course_enrollments_CourseId",
                table: "course_enrollments");

            migrationBuilder.AddColumn<Guid>(
                name: "CourseEnrollmentId",
                table: "lesson_progress",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_lesson_progress_CourseEnrollmentId",
                table: "lesson_progress",
                column: "CourseEnrollmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_lesson_progress_course_enrollments_CourseEnrollmentId",
                table: "lesson_progress",
                column: "CourseEnrollmentId",
                principalTable: "course_enrollments",
                principalColumn: "Id");
        }
    }
}
