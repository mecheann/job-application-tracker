using MediatR;
using Microsoft.EntityFrameworkCore;
using Mnm.Jat.Application.Common.Interfaces;
using Mnm.Jat.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mnm.Jat.Application.Features.Auth.Commands.SignUp
{
    public class SignUpHandler : IRequestHandler<SignUpCommand, Guid>
    {
        private readonly IJatDbContext context;

        public SignUpHandler(IJatDbContext context)
        {
            this.context = context;
        }

        public async Task<Guid> Handle(SignUpCommand request, CancellationToken cancellationToken)
        {
            var userExists = await context.Users.AnyAsync(w => w.Email.Equals(request.Email, StringComparison.OrdinalIgnoreCase), cancellationToken);

            if (userExists)
            {
                throw new Exception("Email already exists");
            }

            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                PasswordHash= BCrypt.Net.BCrypt.HashPassword(request.Password)
            };

            context.Users.Add(user);

            await context.SaveChangesAsync(cancellationToken);

            return user.Id;
        }
    }
}
