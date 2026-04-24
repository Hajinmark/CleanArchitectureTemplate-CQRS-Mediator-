using CleanTeeth.Application.Features.DentalOffices.Commands.CreateDentalOffice;
using CleanTeeth.Application.Features.DentalOffices.Commands.DeleteDentalOffice;
using CleanTeeth.Application.Features.DentalOffices.Commands.UpdateDentalOffice;
using CleanTeeth.Application.Features.DentalOffices.Queries.GetAllDentalOffice;
using CleanTeeth.Application.Features.DentalOffices.Queries.GetDentalOfficeDetail;
using CleanTeeth.Application.Features.DentalOffices.Queries.GetDentalOfficesList;
using CleanTeeth.Application.Features.Patients.Commands.CreatePatient;
using CleanTeeth.Application.Features.Patients.Commands.UpdatePatient;
using CleanTeeth.Application.Features.Patients.Queries.GetPatientById;
using CleanTeeth.Application.Features.Patients.Queries.GetPatientList;
using CleanTeeth.Application.Features.Patients.Commands.UpdatePatient;
using CleanTeeth.Application.Utilities;
using CleanTeeth.Application.Utilities.Common;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CleanTeeth.Application.Features.Patients.Commands.DeletePatient;
using CleanTeeth.Application.Features.Dentists.Commands.CreateDentist;
using CleanTeeth.Application.Features.Dentists.Query.FilterDentist;
using CleanTeeth.Domain.Entities;
using CleanTeeth.Application.Features.Appointments.Query.AppointmentGetById;
using CleanTeeth.Application.Features.Appointments.Query.AppointmentList;
using CleanTeeth.Application.Features.Appointments.Query.AppointmentFilter;
using CleanTeeth.Application.Features.Appointments.Command.CreateAppointment;
using CleanTeeth.Application.Features.Appointments.Command.UpdateStatusAppointment;
using CleanTeeth.Application.Features.Appointments.Command.SendAppointmentReminder;
using CleanTeeth.Application.Features.Users.CreateUser.Command;

namespace CleanTeeth.Application
{
    public static class RegisterApplicationServices
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddTransient<IMediator, SimpleMediator>();
            services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

            services.AddScoped <IRequestHandler<CreateDentalOfficeCommand, Guid>, CreateDentalOfficeCommandHandler>();
            services.AddScoped<IRequestHandler<GetDentalOfficeDetailQuery, DentalOfficeDetailDTO>, GetDentalOfficeDetailQueryHandler>();
            services.AddScoped<IRequestHandler<GetAllDentalOfficeQuery, List<GetAllDentalOfficeDTO>>, GetAllDentalOfficeQueryHandler>();
            services.AddScoped<IRequestHandler<GetDentalOfficesListQuery, List<DentalOfficesListDTO>>, 
                GetDentalOfficesListQueryHandler>();
            services.AddScoped<IRequestHandler<UpdateDentalOfficeCommand>, UpdateDentalOfficeCommandHandler>();
            services.AddScoped<IRequestHandler<DeleteDentalOfficeCommand>, DeleteDentalOfficeCommandHandler>();
            services.AddScoped<IRequestHandler<CreatePatientCommand, string>, CreatePatientCommandHandler>();
            services.AddScoped<IRequestHandler<GetPatientListQuery, PaginatedDTO<GetPatientListDTO>>, GetPatientListQueryHandler>();
            services.AddScoped<IRequestHandler<GetPatientByIdQuery, PatientDTO>, GetPatientByIdQueryHandler>();
            services.AddScoped<IRequestHandler<UpdatePatientCommand, UpdatePatientDTO>, UpdatePatientCommandHandler>();
            services.AddScoped<IRequestHandler<DeletePatientCommand>, DeletePatientCommandHandler>();
            services.AddScoped<IRequestHandler<CreateDentistCommand, string>, CreateDentistCommandHandler>();
            services.AddScoped<IRequestHandler<GetFilteredDentistQuery, IEnumerable<Dentist>>, GetFilteredDentistQueryHandler>();
            services.AddScoped<IRequestHandler<CreateAppointmentCommand, string>, CreateAppointmentCommandHandler>();
            services.AddScoped<IRequestHandler<AppointmentGetByIdQuery, AppointmentGetByIdDTO>, AppointmentGetByIdQueryHandler>();
            services.AddScoped<IRequestHandler<GetAllAppointmentQuery, List<GetAllAppointmentDTO>>, GetAllAppointmentQueryHandler>();
            services.AddScoped<IRequestHandler<AppointmentFilterQuery, IEnumerable<Appointment>>, AppointmentFilterHandler>();
            services.AddScoped<IRequestHandler<UpdateStatusAppointmentCommand, string>, UpdateStatusAppointmentCommandHandler>();
            services.AddScoped<IRequestHandler<SendAppointmentReminderCommand>, SendAppointmentReminderCommandHandler>();
            services.AddScoped<IRequestHandler<UserCreateCommand, string>, UserCreateCommandHandler>();

            return services;
        }
    }
}
