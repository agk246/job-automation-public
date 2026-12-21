using FluentValidation;
using JobAutomation.Application.Common.Interfaces;
using JobAutomation.Domain.Entities;
using JobAutomation.Domain.Enums;
using MediatR;

namespace JobAutomation.Application.Applications.Commands;

public record CreateApplicationCommand(Guid JobId, string UserId, string? Notes) : IRequest<Guid>;

public class CreateApplicationValidator : AbstractValidator<CreateApplicationCommand>
{
  public CreateApplicationValidator()
  {
    RuleFor(x => x.JobId).NotEmpty();
    RuleFor(x => x.UserId).NotEmpty();
  }
}

public class CreateApplicationCommandHandler(IAppDbContext db) : IRequestHandler<CreateApplicationCommand, Guid>
{
  public async Task<Guid> Handle(CreateApplicationCommand cmd, CancellationToken ct)
  {
    var application = new JobApplication
    {
      JobId = cmd.JobId,
      UserId = cmd.UserId,
      Status = ApplicationStatus.Saved,
      Notes = cmd.Notes,
    };

    db.JobApplications.Add(application);
    await db.SaveChangesAsync(ct);

    return application.Id;
  }
}
