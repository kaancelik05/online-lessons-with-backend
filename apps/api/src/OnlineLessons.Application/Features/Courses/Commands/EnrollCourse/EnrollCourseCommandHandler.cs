using MediatR;
using Microsoft.EntityFrameworkCore;
using OnlineLessons.Application.Abstractions;
using OnlineLessons.Application.Features.Courses.Common;
using OnlineLessons.Application.Features.Courses.Queries.GetCourseProgress;
using OnlineLessons.Domain.Entities;

namespace OnlineLessons.Application.Features.Courses.Commands.EnrollCourse;

public sealed class EnrollCourseCommandHandler : IRequestHandler<EnrollCourseCommand, CourseProgressDto>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly ISender _sender;

    public EnrollCourseCommandHandler(
        IApplicationDbContext dbContext,
        ICurrentUserService currentUserService,
        ISender sender)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
        _sender = sender;
    }

    public async Task<CourseProgressDto> Handle(EnrollCourseCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId
            ?? throw new UnauthorizedAccessException("User context is missing.");

        var alreadyEnrolled = await _dbContext.Enrollments
            .AsNoTracking()
            .AnyAsync(e => e.UserId == userId && e.CourseId == request.CourseId, cancellationToken)
            .ConfigureAwait(false);

        if (!alreadyEnrolled)
        {
            var course = await _dbContext.Courses
                .FirstOrDefaultAsync(c => c.Id == request.CourseId, cancellationToken)
                .ConfigureAwait(false)
                ?? throw new InvalidOperationException("Kurs bulunamadı.");

            var learner = await _dbContext.Learners
                .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken)
                .ConfigureAwait(false)
                ?? throw new InvalidOperationException("Kullanıcı profili bulunamadı.");

            var enrollment = CourseEnrollment.Create(learner, course);
            await _dbContext.AddAsync(enrollment, cancellationToken).ConfigureAwait(false);
            await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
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
