using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Exceptions;
using CleanTeeth.Application.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Application.Features.DentalOffices.Queries.GetAllDentalOffice
{
    public class GetAllDentalOfficeQueryHandler : IRequestHandler<GetAllDentalOfficeQuery, List<GetAllDentalOfficeDTO>>
    {
        private readonly IDentalOfficeRepository _repository;   
        public GetAllDentalOfficeQueryHandler(IDentalOfficeRepository _repository)
        {
            this._repository = _repository; 
        }

        public async Task<List<GetAllDentalOfficeDTO>> Handle(GetAllDentalOfficeQuery request)
        {
            var dentalOffice = await _repository.GetAll();

            if (dentalOffice == null)
                throw new NotFoundException();
            
            return dentalOffice.Select(x => new GetAllDentalOfficeDTO
            {
                Id = x.Id,
                Name = x.Name
            }).ToList();
        }
    }
}
