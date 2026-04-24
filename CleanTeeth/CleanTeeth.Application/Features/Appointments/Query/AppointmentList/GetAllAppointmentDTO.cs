using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Application.Features.Appointments.Query.AppointmentList
{
    public class GetAllAppointmentDTO
    {
        public Guid PatientId { get; set; }
        public string PatientName { get; set; } = null!;
        public Guid DentistId { get; set; }
        public string DentistName { get; set; } = null!;
        public Guid DentalOfficeId { get; set; }
        public string DentalOfficeName { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
