using CleanTeeth.Application.Utilities;
using CleanTeeth.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Application.Features.Appointments.Command.UpdateStatusAppointment
{
    public class UpdateStatusAppointmentCommand : IRequest<string>
    {
        public Guid id { get; set; }
        public AppointmentStatus Status { get; set; }
    }
}
