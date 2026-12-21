using JobAutomation.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace JobAutomation.Application.Applications.Commands;

public record DeleteApplicationCommand(Guid ApplicationId, string UserId) : IRequest;

public class DeleteApplicationCommandHandler(IAppDbContext db)
    : IRequestHandler<DeleteApplicationCommand>
{
  public async Task Handle(DeleteApplicationCommand cmd, CancellationToken ct)
  {
    var app = await db.JobApplications
        .FirstOrDefaultAsync(a => a.Id == cmd.ApplicationId && a.UserId == cmd.UserId, ct);

    if (app is null) return; // already gone — treat as success

    db.JobApplications.Remove(app);
    await db.SaveChangesAsync(ct);
  }
}
