using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Mnm.Jat.Application.Common.Interfaces;
using Mnm.Jat.Infrastructure.Authentication;
using Mnm.Jat.Application.Features.Auth.Commands.SignUp;
using Mnm.Jat.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using MediatR;
using Mnm.Jat.Application.Common.Behaviors;
using Mnm.Jat.Infrastructure.Cors;

namespace Mnm.Jat.Infrastructure
{
        public static class DependencyInjection
        {
                public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
                {
                        var connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string missing");
                        //DbContext
                        services.AddDbContext<JatDbContext>(options => options.UseSqlServer(connectionString));
                        services.AddScoped<IJatDbContext, JatDbContext>();

                        //JWT
                        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
                        services.AddScoped<IJwtService, JwtService>();
                        var jwtOptions = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? throw new InvalidOperationException("JWT config is missing");

                        services.AddAuthorization();

                        //Cors
                        var authCookieOptions = configuration.GetSection(AuthCookieOptions.SectionName).Get<AuthCookieOptions>() ?? throw new InvalidOperationException("Auth cookie config missing");
                        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
                        {
                                options.TokenValidationParameters = new TokenValidationParameters
                                {
                                        ValidateIssuer = true,
                                        ValidateAudience = true,
                                        ValidateLifetime = true,
                                        ValidateIssuerSigningKey = true,

                                        ValidIssuer = jwtOptions.Issuer,
                                        ValidAudience = jwtOptions.Audience,

                                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Key))

                                };

                                options.Events = new JwtBearerEvents
                                {
                                        OnMessageReceived = context =>
                                        {
                                                context.Token = context.Request.Cookies[authCookieOptions.Name];
                                                return Task.CompletedTask;
                                        }
                                };
                        });

                        services.Configure<AuthCookieOptions>(configuration.GetSection(AuthCookieOptions.SectionName));
                        services.Configure<CorsOptions>(configuration.GetSection(CorsOptions.SectionName));

                        var corsOptions = configuration.GetSection(CorsOptions.SectionName).Get<CorsOptions>() ?? throw new InvalidOperationException("Cors configuration missing");
                        services.AddCors(options =>
                        {
                                options.AddPolicy(corsOptions.PolicyName, policy =>
                                {
                                        policy.WithOrigins(corsOptions.AllowedOrigins)
                                .AllowAnyHeader()
                                .AllowAnyMethod()
                                .AllowCredentials();
                                });
                        });

                        return services;
                }
        }

}