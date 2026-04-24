using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Security.Repositories;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Security
{
    public static class RegisterIdentityServices
    {
        public static IServiceCollection AddSecurity(this IServiceCollection services)
        {
            services.AddScoped<IIdentityService, ApplicationUserRepository>();

            return services;
        }
    }
}
