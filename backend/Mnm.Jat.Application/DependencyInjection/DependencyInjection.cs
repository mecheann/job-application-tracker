using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Mnm.Jat.Application.Common.Behaviors;
using Mnm.Jat.Application.Features.Auth.Commands.SignUp;

namespace Mnm.Jat.Application
{
        public static class DependencyInjection
        {
                public static IServiceCollection AddApplication(this IServiceCollection services)
                {
                        //mediatr
                        services.AddMediatR(m =>
                        {
                                m.RegisterServicesFromAssembly(typeof(SignUpCommand).Assembly);
                        });

                        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

                        return services;
                }
        }

}