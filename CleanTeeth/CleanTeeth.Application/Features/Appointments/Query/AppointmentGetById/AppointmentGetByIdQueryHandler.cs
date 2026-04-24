using AutoMapper;
using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Application.Features.Appointments.Query.AppointmentGetById
{
    public class AppointmentGetByIdQueryHandler : IRequestHandler<AppointmentGetByIdQuery, AppointmentGetByIdDTO>
    {
        private readonly IAppointmentRepository repository;
        private readonly IMapper mapper;    
        public AppointmentGetByIdQueryHandler(IAppointmentRepository repository, IMapper mapper)
        {
            this.repository = repository;   
            this.mapper = mapper;
        }
        public async Task<AppointmentGetByIdDTO> Handle(AppointmentGetByIdQuery request)
        {
            var data = await repository.GetById(request.Id);
            var dto = mapper.Map<AppointmentGetByIdDTO>(data);  

            //var dto = new AppointmentGetByIdDTO()
            //{
            //    Id = data.Id,
            //    Patient = data.Patient.Name,
            //    DentalOffice = data.DentalOffice.Name,
            //    Dentist = data.Dentist.Name,
            //    StartDate = data.TimeInterval.Start,
            //    EndDate = data.TimeInterval.End,    
            //    Status = data.Status.ToString()
            //};
            return dto;
        }
    }
}
