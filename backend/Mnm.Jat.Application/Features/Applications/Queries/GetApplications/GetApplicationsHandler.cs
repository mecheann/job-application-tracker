using MediatR;
using Microsoft.EntityFrameworkCore;
using Mnm.Jat.Application.Common.Interfaces;
using Mnm.Jat.Application.Common.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mnm.Jat.Application.Features.Applications.Queries.GetApplications
{
    public class GetApplicationsHandler : IRequestHandler<GetApplicationsQuery, List<ApplicationDto>>
    {
        private readonly IJatDbContext context;

        public GetApplicationsHandler(IJatDbContext context)
        {
            this.context = context;
        }

        public async Task<List<ApplicationDto>> Handle(GetApplicationsQuery request, CancellationToken cancellationToken)
        {
            return await context.JobApplications.Where(w => w.UserId == request.UserId).Select(s => new ApplicationDto { Id = s.Id, CompanyName = s.CompanyName, Notes = s.Notes, Status = s.Status }).ToListAsync(cancellationToken);
        }
    }
}
