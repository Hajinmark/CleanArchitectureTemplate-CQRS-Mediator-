using CleanTeeth.Application.Utilities;
using CleanTeeth.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Application.Features.Dentists.Query.FilterDentist
{
    public class GetFilteredDentistQuery : IRequest<IEnumerable<Dentist>>
    {
        public string ? Name { get; set; }
        public string ? Email { get; set; }
    }
}
