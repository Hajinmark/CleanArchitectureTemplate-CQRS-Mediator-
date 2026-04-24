using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Application.Contracts.Repositories.Models.Notifications
{
    public class AppointmentsEmailDataDTO 
    {
        public required Guid Id { get; set; }
        public required string Patient { get; set; }
        public required string Patient_Email { get; set; }
        public required string Dentist { get; set; }
        public required string DentalOffice { get; set; }
        public required DateTime Date { get; set; }
    }

   
    public class AppointmentReminderDTO : AppointmentsEmailDataDTO
    {

    }
}
