using CleanTeeth.Application.Features.DentalOffices.Queries.GetDentalOfficesList;
using CleanTeeth.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Application.Features.Patients.Queries.GetPatientList
{
    internal static class MapperExtensions
    {
        public static GetPatientListDTO ToDTO(this Patient patient)
        {
            var dto = new GetPatientListDTO()
            {
                Id = patient.Id,
                Name = patient.Name,
                Email = patient.Email.ToString()
            };

            return dto;
        }
    }
}
