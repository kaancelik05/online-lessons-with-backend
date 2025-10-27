using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineLessons.Application.Abstractions;
using OnlineLessons.Application.Features.Courses.Common;
using OnlineLessons.Application.Features.Courses.Queries.GetCourseProgress;

namespace OnlineLessons.Application.Features.Courses.Commands.UpdateLessonProgress;

public sealed class UpdateLessonProgressCommandHandler : IRequestHandler<UpdateLessonProgressCommand, CourseProgressDto>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISender _sender;

    public UpdateLessonProgressCommandHandler(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        ISender sender)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _sender = sender;
    }

    public async Task<CourseProgressDto> Handle(UpdateLessonProgressCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId
            ?? throw new UnauthorizedAccessException("User context is missing.");

        var enrollment = await _dbContext.Enrollments
            .Include(e => e.LessonProgressEntries)
            .FirstOrDefaultAsync(
                e => e.UserId == userId && e.CourseId == request.CourseId,
                cancellationToken)
            .ConfigureAwait(false)
            ?? throw new InvalidOperationException("Kursa kayıt bulunamadı.");

        var lessonExists = await _dbContext.Courses
            .Where(c => c.Id == request.CourseId)
            .SelectMany(c => c.Modules.SelectMany(m => m.Lessons))
            .AnyAsync(l => l.Id == request.LessonId, cancellationToken)
            .ConfigureAwait(false);

        if (!lessonExists)
        {
            throw new InvalidOperationException("Ders bulunamadı.");
        }

        var lessonProgress = enrollment.TrackLesson(
            request.LessonId,
            request.IsCompleted,
            request.Score.GetValueOrDefault(),
            out var isNewProgress);

        if (isNewProgress)
        {
            await _dbContext.AddAsync(lessonProgress, cancellationToken).ConfigureAwait(false);
        }

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            var concurrencyDetails = ex.Entries
                .Select(entry =>
                    $"{entry.Entity.GetType().Name}[State={entry.State}]::" +
                    string.Join(",", entry.Properties.Select(p => $"{p.Metadata.Name}={p.CurrentValue}")))
                .ToArray();

            throw new InvalidOperationException($"Concurrency conflict while updating lesson progress. Entries: {string.Join(" | ", concurrencyDetails)}", ex);
        }

        var progress = await _sender
            .Send(new GetCourseProgressQuery(request.CourseId), cancellationToken)
            .ConfigureAwait(false);

        if (progress is null)
        {
            throw new InvalidOperationException("Kurs ilerleme bilgisi alınamadı.");
        }

        return progress;
    }
}
