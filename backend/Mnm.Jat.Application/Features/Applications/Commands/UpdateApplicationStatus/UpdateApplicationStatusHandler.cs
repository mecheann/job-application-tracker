using MediatR;
using Microsoft.EntityFrameworkCore;
using Mnm.Jat.Application.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mnm.Jat.Application.Features.Applications.Commands.UpdateApplicationStatus
{
    public class UpdateApplicationStatusHandler : IRequestHandler<UpdateApplicationStatusCommand>
    {
        private readonly IJatDbContext context;

        public UpdateApplicationStatusHandler(IJatDbContext context)
        {
            this.context = context;
        }

        public async Task Handle(UpdateApplicationStatusCommand request, CancellationToken cancellationToken)
        {
            var application = await context.JobApplications.FirstOrDefaultAsync(x => x.Id == request.ApplicationId && x.UserId == request.UserId, cancellationToken) ?? throw new Exception("No application found");

            application.Status = request.Status;

            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
