using JobAutomation.Application.Common.Interfaces;
using JobAutomation.Application.Resume.Pipeline;
using MediatR;

namespace JobAutomation.Application.Resume.Queries;

public record ExtractJobQuery(string JobText) : IRequest<JobExtractionResult>;

public class ExtractJobQueryHandler(IAIService ai)
    : IRequestHandler<ExtractJobQuery, JobExtractionResult>
{
  public Task<JobExtractionResult> Handle(ExtractJobQuery query, CancellationToken ct) =>
      ai.ExtractJobAsync(query.JobText, ct);
}
