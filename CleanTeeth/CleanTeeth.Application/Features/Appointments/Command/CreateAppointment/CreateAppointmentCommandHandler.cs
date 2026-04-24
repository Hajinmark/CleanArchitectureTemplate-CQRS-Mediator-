using AutoMapper;
using CleanTeeth.Application.Contracts.Persistence;
using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Contracts.Repositories.Models.Notifications;
using CleanTeeth.Application.Exceptions;
using CleanTeeth.Application.Utilities;
using CleanTeeth.Domain.Entities;
using CleanTeeth.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Application.Features.Appointments.Command.CreateAppointment
{
    public class CreateAppointmentCommandHandler : IRequestHandler<CreateAppointmentCommand, string>
    {
        private readonly IAppointmentRepository repository;
        private readonly IUnitOfWork unitOfWork;
        private readonly INotifications notification;
        private readonly IMapper mapper;
        public CreateAppointmentCommandHandler(IAppointmentRepository repository, IUnitOfWork unitOfWork, 
            INotifications notification, IMapper mapper)
        {
            this.repository = repository;
            this.unitOfWork = unitOfWork;
            this.notification = notification;
            this.mapper = mapper;   
        }
        public async Task<string> Handle(CreateAppointmentCommand request)
        {
            var isDentistOverlap = await repository.OverlapExists(request.DentistId, request.StartDate, request.EndDate);

            if (isDentistOverlap)
                throw new CustomValidationException("Dentist schedule was overlap");

            var timeInterval = new TimeInterval(request.StartDate, request.EndDate);

            var appointment = new Appointment(
                request.PatientId, 
                request.DentistId, 
                request.DentalOfficeId,
                timeInterval
            );

            Guid? id = null;

            try
            {
                var result = await repository.Add(appointment);
                await unitOfWork.Commit();

                id = result.Id;

                var appointmentDB = await repository.GetById(id.Value);
                //var email = await repository.GetEmail(appointment.Dentist.Id);

                var notificationDTO = mapper.Map<AppointmentConfirmationDTO>(appointmentDB);

                await notification.SendAppointmentConfirmation(notificationDTO);

                return "Successfully Inserted";

                
            }
            catch
            {
                await unitOfWork.Rollback();
                throw;
            }
            
        }
    }
}
