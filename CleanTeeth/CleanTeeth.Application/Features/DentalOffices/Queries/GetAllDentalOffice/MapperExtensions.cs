using CleanTeeth.Application.Features.DentalOffices.Queries.GetDentalOfficeDetail;
using CleanTeeth.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Application.Features.DentalOffices.Queries.GetAllDentalOffice
{
    internal static class MapperExtensions
    {
        public static GetAllDentalOfficeDTO ToDTO(this DentalOffice dentalOffice)
        {
            var dto = new GetAllDentalOfficeDTO()
            {
                Id = dentalOffice.Id,
                Name = dentalOffice.Name
            };

            return dto;
        }
    }
}
