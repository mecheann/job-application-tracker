using MediatR;
using Mnm.Jat.Application.Common.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mnm.Jat.Application.Features.Auth.Commands.SignIn
{
    public record SignInCommand(string Email, string Password) : IRequest<AuthResponse>;
}
