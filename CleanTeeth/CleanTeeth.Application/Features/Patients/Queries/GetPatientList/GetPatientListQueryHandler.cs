using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Utilities;
using CleanTeeth.Application.Utilities.Common;
using CleanTeeth.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Application.Features.Patients.Queries.GetPatientList
{
    public class GetPatientListQueryHandler : IRequestHandler<GetPatientListQuery, PaginatedDTO<GetPatientListDTO>>
    {
        private readonly IPatientRepository repository;
        public GetPatientListQueryHandler(IPatientRepository repository)
        {
            this.repository = repository;
        }
        public async Task<PaginatedDTO<GetPatientListDTO>> Handle(GetPatientListQuery request)
        {
            //var patients = await repository.GetAll();
            var patients = await repository.GetFiltered(request);
            var totalAmountOfRecords = await repository.GetTotalAmountOfRecords();
            /*
            var dto = patients
                      .Select(a => new GetPatientListDTO
                      {
                        Name = a.Name,
                        Email = a.Email.ToString()
                      }).ToList();  
            */

            var dto = patients
                    .Select(patient => patient.ToDTO())
                    .ToList();

            var paginatedDTO = new PaginatedDTO<GetPatientListDTO>
            {
                Elements = dto,
                TotalAmountsOfRecords = totalAmountOfRecords
            };
            return paginatedDTO; 
           
        }
    }
}
