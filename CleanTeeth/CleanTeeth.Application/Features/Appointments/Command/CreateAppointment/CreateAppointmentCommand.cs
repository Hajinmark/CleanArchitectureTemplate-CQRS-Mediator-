using CleanTeeth.Application.Utilities;
using CleanTeeth.Domain.Enums;
using CleanTeeth.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Application.Features.Appointments.Command.CreateAppointment
{
    public class CreateAppointmentCommand : IRequest<string>
    {
        public Guid PatientId { get;  set; }
        public Guid DentistId { get;  set; }
        public Guid DentalOfficeId { get;  set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
