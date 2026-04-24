
using CleanTeeth.Application.Features.Appointments.Command.SendAppointmentReminder;
using CleanTeeth.Application.Utilities;

namespace CleanTeeth.API.Jobs
{
    public class AppointmentReminderJob : BackgroundService
    {
        private readonly IServiceScopeFactory serviceScope;
        private readonly TimeZoneInfo timeZonePH = TimeZoneInfo.FindSystemTimeZoneById("Singapore Standard Time");

        public AppointmentReminderJob(IServiceScopeFactory serviceScope)
        {
            this.serviceScope = serviceScope;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while(!stoppingToken.IsCancellationRequested)
            {
                var now = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timeZonePH);

                if (now.Hour == 15 && now.Minute == 03)
                {
                    using var scope = serviceScope.CreateScope();
                    var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                    await mediator.Send(new SendAppointmentReminderCommand());
                }
                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            }
            

        }
    }
}
