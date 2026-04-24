using CleanTeeth.Application.Features.Appointments.Command.CreateAppointment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Application.Contracts.Repositories.Models.Notifications
{
    public interface INotifications
    {
        Task SendAppointmentConfirmation(AppointmentConfirmationDTO request);
        Task SendAppointmentReminder(AppointmentReminderDTO request);
    }
}
