using MediatR;
using Mnm.Jat.Application.Common.Interfaces;
using Mnm.Jat.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mnm.Jat.Application.Features.Applications.Commands.CreateApplication
{
    public class CreateApplicationHandler : IRequestHandler<CreateApplicationCommand, Guid>
    {
        private readonly IJatDbContext context;

        public CreateApplicationHandler(IJatDbContext context)
        {
            this.context = context;
        }

        public async Task<Guid> Handle(CreateApplicationCommand request, CancellationToken cancellationToken)
        {
            var application = new JobApplication
            {
                Id = Guid.NewGuid(),
                CompanyName = request.CompanyName,
                Position = request.Position,
                Notes = request.Notes,
                Status = ApplicationStatus.Interested,
                UserId = request.UserId,
                CreatedAt = DateTime.UtcNow
            };

            context.JobApplications.Add(application);

            await context.SaveChangesAsync(cancellationToken);

            return application.Id;
        }
    }
}
