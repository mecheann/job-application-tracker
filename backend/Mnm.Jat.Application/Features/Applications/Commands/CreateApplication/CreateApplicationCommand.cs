using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mnm.Jat.Application.Features.Applications.Commands.CreateApplication
{
    public record CreateApplicationCommand(string CompanyName, string Position, string Notes, Guid UserId) : IRequest<Guid>;
}
