using MediatR;
using Mnm.Jat.Application.Common.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mnm.Jat.Application.Features.Applications.Queries.GetApplications
{
    public record GetApplicationsQuery(Guid UserId) : IRequest<List<ApplicationDto>>;
}
