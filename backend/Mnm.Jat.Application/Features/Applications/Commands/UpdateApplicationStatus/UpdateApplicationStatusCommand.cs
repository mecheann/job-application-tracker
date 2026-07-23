using MediatR;
using Mnm.Jat.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mnm.Jat.Application.Features.Applications.Commands.UpdateApplicationStatus
{
    public record UpdateApplicationStatusCommand(Guid ApplicationId, Guid UserId, ApplicationStatus Status) : IRequest;
}
