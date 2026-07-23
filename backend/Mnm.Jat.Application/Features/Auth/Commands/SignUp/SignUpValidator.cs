using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mnm.Jat.Application.Features.Auth.Commands.SignUp
{
    public class SignUpValidator : AbstractValidator<SignUpCommand>
    {
        public SignUpValidator()
        {
            RuleFor(x => x.FirstName).NotEmpty();
            RuleFor(x => x.LastName).NotEmpty();
            RuleFor(x => x.Email).EmailAddress();
            RuleFor(x => x.Password)
                .NotEmpty()
                .MinimumLength(8)
                .Matches("[A-Z]").WithMessage("Password must contain at least one uppercase")
                .Matches("[a-z]").WithMessage("Password must contain at least one lowercase")
                .Matches(@"\d").WithMessage("Passwod must contain at least one number")
                .Matches("[][\"\"!@$%^&*(){}:;<>,.?/+_=|\\'~\\\\-]").WithMessage("Password must contain at least one special character");
        }
    }
}
