using CleanTeeth.Application.Contracts.Repositories.Models.Notifications;
using CleanTeeth.Infrastructure.Notification;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Infrastructure
{
    public static class RegisterInfrastructureServices
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
        {
            services.AddScoped<INotifications, EmailService>();
            return services;
        }
    }
}
