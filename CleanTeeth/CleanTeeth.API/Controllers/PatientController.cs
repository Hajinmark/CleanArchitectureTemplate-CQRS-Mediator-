using CleanTeeth.API.DTOs.Patients;
using CleanTeeth.Application.Features.DentalOffices.Queries.GetAllDentalOffice;
using CleanTeeth.Application.Features.Patients.Commands;
using CleanTeeth.Application.Features.Patients.Commands.CreatePatient;
using CleanTeeth.Application.Features.Patients.Commands.DeletePatient;
using CleanTeeth.Application.Features.Patients.Commands.UpdatePatient;
using CleanTeeth.Application.Features.Patients.Queries.GetPatientById;
using CleanTeeth.Application.Features.Patients.Queries.GetPatientList;
using CleanTeeth.Application.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CleanTeeth.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientController : ControllerBase
    {
        private readonly IMediator mediator;
        public PatientController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpPost("Add")]
        public async Task<ActionResult<string>> Add(CreatePatientDTO request)
        {
            var command = new CreatePatientCommand
            {
                Name = request.Name,
                Email = request.Email
            };

            var result = await mediator.Send(command);
            return Ok(result);
        }

        [HttpGet("GetAll")]
        public async Task<ActionResult<List<GetAllPatientDTO>>> GetAll()
        {
            var command = new GetPatientListQuery();
            var result = await mediator.Send(command);

            return Ok(result);
        }

        [HttpGet("GetById")]
        public async Task<ActionResult<GetPatientDTO>> GetById(Guid Id)
        {
            var command = new GetPatientByIdQuery()
            {
                Id = Id
            };

            var result = await mediator.Send(command);

            return Ok(result);
        }

        [HttpPut("UpdatePatient")] 
        public async Task<ActionResult<PatientUpdateDTO>> UpdatePatient(Guid Id, PatientUpdateDTO request)
        {
            var command = new UpdatePatientCommand()
            {
                Id = Id,
                Name = request.Name,
                Email = request.Email   
            };

            var result = await mediator.Send(command);
            return Ok(result);
        }

        [HttpDelete("DeletePatient")]
        public async Task<ActionResult> DeletePatient(Guid Id)
        {
            var command = new DeletePatientCommand()
            {
                Id = Id,
            };

            await mediator.Send(command);
            return NoContent();
        }
    }
}
