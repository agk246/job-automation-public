using FluentValidation;
using JobAutomation.Application.Common.Interfaces;
using JobAutomation.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JobAutomation.Application.Applications.Commands;

public record UpdateApplicationStatusCommand(Guid Id, string UserId, ApplicationStatus Status, string? Notes)
    : IRequest;

public class UpdateApplicationStatusValidator : AbstractValidator<UpdateApplicationStatusCommand>
{
  public UpdateApplicationStatusValidator()
  {
    RuleFor(x => x.Id).NotEmpty();
    RuleFor(x => x.UserId).NotEmpty();
  }
}

public class UpdateApplicationStatusCommandHandler(IAppDbContext db)
    : IRequestHandler<UpdateApplicationStatusCommand>
{
  public async Task Handle(UpdateApplicationStatusCommand cmd, CancellationToken ct)
  {
    var app = await db.JobApplications
        .FirstOrDefaultAsync(a => a.Id == cmd.Id && a.UserId == cmd.UserId, ct)
        ?? throw new KeyNotFoundException($"Application {cmd.Id} not found.");

    app.Status = cmd.Status;
    app.UpdatedAt = DateTime.UtcNow;

    if (cmd.Status == ApplicationStatus.Applied)
      app.AppliedAt = DateTime.UtcNow;

    if (cmd.Notes is not null)
      app.Notes = cmd.Notes;

    await db.SaveChangesAsync(ct);
  }
}
