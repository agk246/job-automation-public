using JobAutomation.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JobAutomation.Application.AI.Queries;

// applicationId — NOT jobId; we look up the job via the application
public record GenerateCoverLetterQuery(Guid ApplicationId, string UserId) : IRequest<string>;

public class GenerateCoverLetterQueryHandler(IAppDbContext db, IAIService aiService)
    : IRequestHandler<GenerateCoverLetterQuery, string>
{
  public async Task<string> Handle(GenerateCoverLetterQuery q, CancellationToken ct)
  {
    var application = await db.JobApplications
        .AsNoTracking()
        .Include(a => a.Job)
        .Include(a => a.User)
        .FirstOrDefaultAsync(a => a.Id == q.ApplicationId && a.UserId == q.UserId, ct)
        ?? throw new KeyNotFoundException($"Application {q.ApplicationId} not found.");

    var resumeText = application.User?.ResumeText ?? "No resume provided.";

    return await aiService.GenerateCoverLetterAsync(application.Job.Description, resumeText, ct);
  }
}
