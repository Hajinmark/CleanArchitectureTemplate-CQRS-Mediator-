namespace CleanTeeth.API.DTOs.Appointment
{
    public class ListAppointmentDTO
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
