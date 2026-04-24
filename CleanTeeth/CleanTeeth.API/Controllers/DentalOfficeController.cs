using CleanTeeth.API.DTOs.DentalOffices;
using CleanTeeth.Application.Features.DentalOffices.Commands.CreateDentalOffice;
using CleanTeeth.Application.Features.DentalOffices.Commands.DeleteDentalOffice;
using CleanTeeth.Application.Features.DentalOffices.Commands.UpdateDentalOffice;
using CleanTeeth.Application.Features.DentalOffices.Queries.GetAllDentalOffice;
using CleanTeeth.Application.Features.DentalOffices.Queries.GetDentalOfficeDetail;
using CleanTeeth.Application.Features.DentalOffices.Queries.GetDentalOfficesList;
using CleanTeeth.Application.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using GetAllDentalOfficeDTO = CleanTeeth.API.DTOs.DentalOffices.GetAllDentalOfficeDTO;

namespace CleanTeeth.API.Controllers
{

    [Route("api/dentaloffices")]
    [ApiController]
    //[Authorize]
    public class DentalOfficeController : ControllerBase
    {
        private readonly IMediator mediator;
        public DentalOfficeController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpDelete("{Id}")]
        public async Task<IActionResult> Delete(Guid Id)
        {
            var command = new DeleteDentalOfficeCommand()
            { 
                Id = Id
            };

            await mediator.Send(command);
            return NoContent();

        }

        [HttpPut("{Id}")]
        public async Task<IActionResult> Put(Guid Id, UpdateDentalOfficeDTO request)
        {
            var command = new UpdateDentalOfficeCommand()
            {
                Id = Id,
                Name = request.Name
            };

            await mediator.Send(command);
            return NoContent();
        }

        [HttpGet]
        public async Task<ActionResult<List<DentalOfficesListDTO>>> Get()
        {
            var query = new GetDentalOfficesListQuery();
            var result = await mediator.Send(query);

            return Ok(result);  

        }

        //[HttpGet("GetAllDentalOffices")]
        //public async Task<ActionResult<List<GetAllDentalOfficeDTO>>> GetAllDentalOffices()
        //{
        //    var query = new GetAllDentalOfficeQuery();
        //    var result = await mediator.Send(query);

        //    return Ok(result);
        //}


        [HttpGet("{id}")]
        public async Task<ActionResult> Get(Guid id)
        {
            var command = new GetDentalOfficeDetailQuery
            {
                Id = id
            };

            var result = await mediator.Send(command);
            return Ok(result);
        }


        [HttpPost]
        public async Task<IActionResult> Post(CreateDentalOfficeDTO createDentalOfficeDTO)
        {
            var command = new CreateDentalOfficeCommand
            { 
                Name  = createDentalOfficeDTO.Name,     
            };

            await mediator.Send(command);
            return Ok();
        }

    }
}
