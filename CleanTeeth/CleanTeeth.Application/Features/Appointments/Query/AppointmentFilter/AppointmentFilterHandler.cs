using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Contracts.Repositories.Models;
using CleanTeeth.Application.Features.Appointments.Query.AppointmentList;
using CleanTeeth.Application.Utilities;
using CleanTeeth.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Application.Features.Appointments.Query.AppointmentFilter
{
    public class AppointmentFilterHandler : IRequestHandler<AppointmentFilterQuery, IEnumerable<Appointment>>
    {
        private readonly IAppointmentRepository repository;
        public AppointmentFilterHandler(IAppointmentRepository repository)
        {
            this.repository = repository;   
        }
        public async Task<IEnumerable<Appointment>> Handle(AppointmentFilterQuery request)
        {
            var appointment = await repository.GetFiltered(request);
            return appointment;
        }
    }
}
