using JobAutomation.Application.Common.Interfaces;
using MediatR;

namespace JobAutomation.Application.Resume.Queries;

public record GetMarketSkillsQuery(string? JobDomain = null)
    : IRequest<List<SkillCategoryGroup>>;

public class GetMarketSkillsQueryHandler(ISkillLearningRepository skillRepo)
    : IRequestHandler<GetMarketSkillsQuery, List<SkillCategoryGroup>>
{
  public Task<List<SkillCategoryGroup>> Handle(GetMarketSkillsQuery query, CancellationToken ct)
      => skillRepo.GetGroupedByCategoryAsync(query.JobDomain, ct);
}
