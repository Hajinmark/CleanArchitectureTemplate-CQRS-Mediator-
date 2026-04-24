using AutoMapper;
using CleanTeeth.Application.Contracts.Repositories.Models.Notifications;
using CleanTeeth.Application.Features.Appointments.Command.CreateAppointment;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Infrastructure.Notification
{
    public class EmailService : INotifications
    {
        private readonly IConfiguration configuration;
        public EmailService(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public async Task SendAppointmentConfirmation(AppointmentConfirmationDTO request)
        {
            var subject = "Appointment Confirmation - Clean Teeth";
            var body = $"""
                Dear, {request.Patient},

                Your appointment with Dr. {request.Dentist} has been scheduled for {request.Date.ToString("f", new CultureInfo("es-DO"))} in the office {request.DentalOffice}.

                We will be waiting for you.

                Clean Teeth team
                """;

            await SendEmail(request.Patient_Email, subject, body);
        }

        public async Task SendAppointmentReminder(AppointmentReminderDTO request)
        {
            var subject = "Appointment Reminder - Clean Teeth";
            var body = $"""
                Dear {request.Patient},

                This is a reminder for your appointment with Dr. {request.Dentist} on {request.Date.ToString("f", new CultureInfo("es-DO"))} in the office {request.DentalOffice}.

                We will be waiting for you.

                Clean Teeth team
                """;

            await SendEmail(request.Patient_Email, subject, body);
        }

        private async Task SendEmail(string to, string subject, string body)
        {
            string cleaned = to
                .Replace("Email { Value = ", "")
                .Replace(" }", "");
            try
            {
                var from = configuration["EmailSettings:Email"];
                var password = configuration["EmailSettings:Password"];
                var host = configuration["EmailSettings:Host"];
                var port = int.Parse(configuration["EmailSettings:Port"] ?? "25");

                var receiver = cleaned;
                using var smtpClient = new SmtpClient(host, port)
                {
                    EnableSsl = true,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(from, password)
                };

                using var message = new MailMessage(from, receiver, subject, body);
                await smtpClient.SendMailAsync(message);
            }
            catch
            {
                // Consider logging 'ex' here before rethrowing in real code.
                throw;
            }
        }
    }
}
