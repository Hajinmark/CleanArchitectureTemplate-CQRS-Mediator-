using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Security.Models;
using CleanTeeth.Security.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Security
{
    public static class RegisterSecurityServices
    {
        public static void AddSecurityServices(this IServiceCollection services)
        {
            services.AddAuthentication(IdentityConstants.BearerScheme).AddBearerToken(IdentityConstants.BearerScheme);

            services.AddAuthorization();

            services.AddDbContext<CleanTeethSecurityDbContext>(options =>
            options.UseSqlServer("name=CleanTeethConnectionString"));

            services.AddIdentityCore<User>()
            .AddEntityFrameworkStores<CleanTeethSecurityDbContext>()
            .AddApiEndpoints();

        }
    }
}
