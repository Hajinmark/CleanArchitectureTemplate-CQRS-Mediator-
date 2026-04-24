using AutoMapper;
using AutoMapper.QueryableExtensions;
using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Contracts.Repositories.Models;
using CleanTeeth.Application.Exceptions;
using CleanTeeth.Application.Features.Appointments.Query.AppointmentFilter;
using CleanTeeth.Application.Features.Appointments.Query.AppointmentList;
using CleanTeeth.Domain.Entities;
using CleanTeeth.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace CleanTeeth.Persistence.Repositories
{
    public class AppointmentRepository : Repository<Appointment>, IAppointmentRepository
    {
        private readonly CleanTeethDbContext context;
        private readonly IMapper mapper;
        public AppointmentRepository(CleanTeethDbContext context, IMapper mapper) : base(context)
        {
            this.context = context;
            this.mapper = mapper;
        }

        public async Task<List<GetAllAppointmentDTO>> GetAllAppointment()
        {
            var result = from a in context.Appointments
                         join p in context.Patients
                         on a.PatientId equals p.Id
                         join d in context.Dentists
                         on a.DentistId equals d.Id
                         join dt in context.DentalOffices
                         on a.DentalOfficeId equals dt.Id
                         select new GetAllAppointmentDTO
                         {
                             PatientName = p.Name,
                             PatientId = p.Id,
                             DentistId = d.Id,
                             DentistName = d.Name,
                             DentalOfficeId = dt.Id,
                             DentalOfficeName = dt.Name,
                             StartDate = a.TimeInterval.Start,
                             EndDate = a.TimeInterval.End
                         };

            //var appointmentList = await result
            //    .ProjectTo<GetAllAppointmentDTO>(mapper.ConfigurationProvider)
            //    .ToListAsync();   
            //return appointmentList;
            var list = await result.ToListAsync();
            return list;
        }

        public async Task<bool> OverlapExists(Guid dentistId, DateTime start, DateTime end)
        {
            var appointment = await context.Appointments
                .Where(x => x.DentistId == dentistId &&
                x.Status == Domain.Enums.AppointmentStatus.Scheduled &&
                start < x.TimeInterval.End && end > x.TimeInterval.Start).AnyAsync();

            return appointment;
        }

        new public async Task<Appointment?> GetById(Guid id)
        {
            return await context.Appointments
                .Include(x => x.Patient)
                .Include(x => x.Dentist)
                .Include(x => x.DentalOffice)
                .FirstOrDefaultAsync(x => x.Id == id); 
        }

        public async Task<IEnumerable<Appointment>> GetFiltered(AppointmentsFilterDTO request)
        {
            var queryable = context.Appointments
                .Include(x => x.Patient)
                .Include(x => x.Dentist)
                .Include(x => x.DentalOffice)
                .AsQueryable();

            if (request.PatientId.HasValue)
                queryable = queryable.Where(x => x.PatientId == request.PatientId);

            if (request.DentistId.HasValue)
                queryable = queryable.Where(x => x.DentistId == request.DentistId);

            if (request.DentalOfficeId.HasValue)
                queryable = queryable.Where(x => x.DentalOfficeId == request.DentalOfficeId);

            if (request.AppointmentStatus is not null)
                queryable = queryable.Where(x => x.Status == request.AppointmentStatus);

            //if (!string.IsNullOrWhiteSpace(request.StartDate.ToString()))
            //    queryable = queryable.Where(x => x.TimeInterval.Start >= request.StartDate
            //                                && x.TimeInterval.End <= request.EndDate);
            if (request.StartDate.HasValue && request.EndDate.HasValue)
            {
                queryable.Where(x => x.TimeInterval.Start >= request.StartDate
                        && x.TimeInterval.End <= request.EndDate)
                       .OrderBy(x => x.TimeInterval.Start);
            }

            return await queryable.ToListAsync();
        }

        public async Task<string> GetEmail(Guid dentistId)
        {
            var email = await context.Appointments
                .Where(x => x.DentistId == dentistId)
                .Select(x => x.Dentist.Email.Value)
                .FirstOrDefaultAsync();

            if (string.IsNullOrWhiteSpace(email))
                throw new NotFoundException();

            return email;
        }
    }
}
