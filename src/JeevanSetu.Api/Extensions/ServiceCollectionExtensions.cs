using System.Reflection;
using FluentValidation;
using JeevanSetu.Application.Common;
using JeevanSetu.Application.Features.Citizens.Commands.RegisterCitizen;
using JeevanSetu.Infrastructure.Services;
using JeevanSetu.Persistence.Context;
using MediatR;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace JeevanSetu.Api.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(RegisterCitizenCommandHandler).Assembly));
            services.AddValidatorsFromAssemblyContaining<RegisterCitizenCommandValidator>();
            services.AddScoped<IJeevanIdGenerator, JeevanIdGenerator>();
            services.AddScoped<ISensitiveDataProtector, SensitiveDataProtector>();
            return services;
        }

        public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
            services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());
            return services;
        }
    }
}
