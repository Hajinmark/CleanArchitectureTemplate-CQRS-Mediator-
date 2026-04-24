using AutoMapper;
using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Exceptions;
using CleanTeeth.Application.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Application.Features.Appointments.Query.AppointmentList
{
    public class GetAllAppointmentQueryHandler : IRequestHandler<GetAllAppointmentQuery, List<GetAllAppointmentDTO>>
    {
        private readonly IAppointmentRepository repository;
        private readonly IMapper mapper;
        public GetAllAppointmentQueryHandler(IAppointmentRepository repository, IMapper mapper)
        {
            this.repository = repository;
            this.mapper = mapper;
        }
        public async Task<List<GetAllAppointmentDTO>> Handle(GetAllAppointmentQuery request)
        {
            var appointments = await repository.GetAllAppointment();

            if (appointments == null)
                throw new NotFoundException();

            var dto = mapper.Map<List<GetAllAppointmentDTO>>(appointments);
            return dto;
        }
    }
}
