using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Exceptions;
using CleanTeeth.Application.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Application.Features.Patients.Queries.GetPatientById
{
    public class GetPatientByIdQueryHandler : IRequestHandler<GetPatientByIdQuery, PatientDTO>
    {
        private readonly IPatientRepository repository;
        public GetPatientByIdQueryHandler(IPatientRepository repository)
        {
            this.repository = repository;   
        }
        public async Task<PatientDTO> Handle(GetPatientByIdQuery request)
        {
            var patient = await repository.GetById(request.Id);

            if (patient == null)
                throw new NotFoundException();

            try
            {
                var dto = new PatientDTO
                {
                    Id = request.Id,
                    Name = patient.Name,
                    Email = patient.Email.ToString()
                };

                return dto;
            }
            catch(Exception)
            {
                throw;
            }
            
        }
    }
}
