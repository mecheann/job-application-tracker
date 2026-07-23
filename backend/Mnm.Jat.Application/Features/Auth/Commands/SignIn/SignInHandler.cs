using MediatR;
using Microsoft.EntityFrameworkCore;
using Mnm.Jat.Application.Common.Interfaces;
using Mnm.Jat.Application.Common.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mnm.Jat.Application.Features.Auth.Commands.SignIn
{
    public class SignInHandler : IRequestHandler<SignInCommand, AuthResponse>
    {
        private readonly IJatDbContext context;
        private readonly IJwtService jwtService;

        public SignInHandler(IJatDbContext context, IJwtService jwtService)
        {
            this.context = context;
            this.jwtService = jwtService;
        }

        public async Task<AuthResponse> Handle(SignInCommand request, CancellationToken cancellationToken)
        {
            var user = await context.Users.FirstOrDefaultAsync(x => x.Email.Equals(request.Email, StringComparison.OrdinalIgnoreCase), cancellationToken);

            if (user == null) throw new UnauthorizedAccessException();

            var isPasswordValid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);

            if (!isPasswordValid)
            {
                throw new UnauthorizedAccessException();
            }

            return new AuthResponse
            {
                Token = jwtService.GenerateToken(user)
            };
        }
    }
}
