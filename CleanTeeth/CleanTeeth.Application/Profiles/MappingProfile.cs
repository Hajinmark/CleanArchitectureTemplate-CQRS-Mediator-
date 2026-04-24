using AutoMapper;
using CleanTeeth.Application.Contracts.Repositories.Models;
using CleanTeeth.Application.Features.Appointments.Command.CreateAppointment;
using CleanTeeth.Application.Features.Appointments.Query.AppointmentGetById;
using CleanTeeth.Application.Features.Appointments.Query.AppointmentList;
using CleanTeeth.Application.Features.Patients.Commands.UpdatePatient;
using CleanTeeth.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace CleanTeeth.Application.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Patient, UpdatePatientDTO>();
            CreateMap<Appointment, GetAllAppointmentDTO>()
                .ForMember(dest => dest.DentistId,
                    opt => opt.MapFrom(src => src.DentistId))
                .ForMember(dest => dest.PatientId,
                    opt => opt.MapFrom(src => src.PatientId))
                .ForMember(dest => dest.DentalOfficeId,
                    opt => opt.MapFrom(src => src.DentalOfficeId))
                .ForMember(dest => dest.PatientName,
                    opt => opt.MapFrom(src => src.Patient!.Name))
                .ForMember(dest => dest.DentistName,
                    opt => opt.MapFrom(src => src.Dentist!.Name))
                .ForMember(dest => dest.DentalOfficeName,
                    opt => opt.MapFrom(src => src.DentalOffice!.Name))
                .ForMember(dest => dest.StartDate,
                    opt => opt.MapFrom(src => src.TimeInterval.Start))
                .ForMember(dest => dest.EndDate,
                    opt => opt.MapFrom(src => src.TimeInterval.End));

            CreateMap<Appointment, AppointmentGetByIdDTO>()
                 .ForMember(dest => dest.Patient,
                    opt => opt.MapFrom(src => src.Patient!.Name))
                 .ForMember(dest => dest.Dentist,
                    opt => opt.MapFrom(src => src.Dentist!.Name))
                 .ForMember(dest => dest.DentalOffice,
                    opt => opt.MapFrom(src => src.DentalOffice!.Name))
                 .ForMember(dest => dest.StartDate,
                    opt => opt.MapFrom(src => src.TimeInterval.Start))
                 .ForMember(dest => dest.EndDate,
                    opt => opt.MapFrom(src => src.TimeInterval.End))
                 .ForMember(dest => dest.Status,
                    opt => opt.MapFrom(src => src.Status));

            CreateMap<Appointment, AppointmentConfirmationDTO>()
                .ForMember(dest => dest.Id,
                    opt => opt.MapFrom(src => src.Id))
                 .ForMember(dest => dest.Patient,
                    opt => opt.MapFrom(src => src.Patient!.Name))
                .ForMember(dest => dest.Patient_Email,
                    opt => opt.MapFrom(src => src.Patient!.Email))
                .ForMember(dest => dest.Dentist,
                    opt => opt.MapFrom(src => src.Dentist!.Name))
                .ForMember(dest => dest.DentalOffice,
                    opt => opt.MapFrom(src => src.DentalOffice!.Name))
                .ForMember(dest => dest.Date,
                    opt => opt.MapFrom(src => src.TimeInterval.Start));

            CreateMap<Appointment, AppointmentsFilterDTO>()
                 .ForMember(dest => dest.PatientId,
                    opt => opt.MapFrom(src => src.Patient!.Id))
                .ForMember(dest => dest.DentistId,
                    opt => opt.MapFrom(src => src.Dentist!.Id))
                .ForMember(dest => dest.DentalOfficeId,
                    opt => opt.MapFrom(src => src.Dentist!.Id))
                .ForMember(dest => dest.StartDate,
                    opt => opt.MapFrom(src => src.TimeInterval.Start))
                .ForMember(dest => dest.EndDate,
                    opt => opt.MapFrom(src => src.TimeInterval.End));

        }
    }
}
