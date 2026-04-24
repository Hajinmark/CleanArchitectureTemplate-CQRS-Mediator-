using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Exceptions;
using CleanTeeth.Application.Utilities;
using CleanTeeth.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Application.Features.Dentists.Query.FilterDentist
{
    public class GetFilteredDentistQueryHandler : IRequestHandler<GetFilteredDentistQuery, IEnumerable<Dentist>>
    {
        private readonly IDentistRepository repository;
        public GetFilteredDentistQueryHandler(IDentistRepository repository)
        {
            this.repository = repository;
        }
        public async Task<IEnumerable<Dentist>> Handle(GetFilteredDentistQuery request)
        {
            var dentist = await repository.GetFiltered(request.Name, request.Email);

            try
            {
                if (dentist == null)
                    throw new NotFoundException();

                return dentist;
            }
            catch
            {
                throw;
            }
        }
    }
}
