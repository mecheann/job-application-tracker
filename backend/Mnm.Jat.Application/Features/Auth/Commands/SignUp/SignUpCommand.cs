using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mnm.Jat.Application.Features.Auth.Commands.SignUp
{
    public record SignUpCommand(string FirstName, string LastName, string Email, string Password) : IRequest<Guid>;
}
