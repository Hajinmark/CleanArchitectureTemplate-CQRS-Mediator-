using CleanTeeth.API.DTOs.Dentists;
using CleanTeeth.Application.Features.DentalOffices.Commands.CreateDentalOffice;
using CleanTeeth.Application.Features.Dentists.Commands;
using CleanTeeth.Application.Features.Dentists.Commands.CreateDentist;
using CleanTeeth.Application.Features.Dentists.Query.FilterDentist;
using CleanTeeth.Application.Utilities;
using CleanTeeth.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CleanTeeth.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DentistController : ControllerBase
    {
        private readonly IMediator mediator;

        public DentistController(IMediator mediator)
        {
            this.mediator = mediator;   
        }

        [HttpPost("CreateDentist")]
        public async Task<ActionResult<string>> CreateDentist(CreateDentistDTO request)
        {
            var command = new CreateDentistCommand()
            {
                Name = request.Name,
                Email = request.Email
            };

            var result = await mediator.Send(command);
            return Ok(result);
        }

        [HttpGet("GetFiltered")]
        public async Task<ActionResult<IEnumerable<Dentist>>> GetFiltered(string ? name, string ? email)
        {
            var command = new GetFilteredDentistQuery
            {
                Name = name,
                Email = email
            };

            var result = await mediator.Send(command);
            return Ok(result);
        }
    }
}
