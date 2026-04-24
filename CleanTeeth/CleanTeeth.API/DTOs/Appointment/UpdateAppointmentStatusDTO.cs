using CleanTeeth.Domain.Enums;

namespace CleanTeeth.API.DTOs.Appointment
{
    public class UpdateAppointmentStatusDTO
    {
        public required Guid Id { get; set; }
        public AppointmentStatus Status { get; set; }
    }
}
