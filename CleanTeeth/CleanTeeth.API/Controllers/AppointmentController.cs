using CleanTeeth.API.DTOs.Appointment;
using CleanTeeth.Application.Features.Appointments.Command;
using CleanTeeth.Application.Features.Appointments.Command.CreateAppointment;
using CleanTeeth.Application.Features.Appointments.Command.UpdateStatusAppointment;
using CleanTeeth.Application.Features.Appointments.Query.AppointmentFilter;
using CleanTeeth.Application.Features.Appointments.Query.AppointmentGetById;
using CleanTeeth.Application.Features.Appointments.Query.AppointmentList;
using CleanTeeth.Application.Utilities;
using CleanTeeth.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CleanTeeth.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentController : ControllerBase
    {
        private readonly IMediator mediator;
        public AppointmentController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpPost("CreateAppointment")]
        public async Task<ActionResult<string>> CreateAppointment(CreateAppointmentDTO request)
        {
            var command = new CreateAppointmentCommand()
            {
                PatientId = request.PatientId,
                DentistId = request.DentistId,
                DentalOfficeId = request.DentalOfficeId,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
            };

            var result = await this.mediator.Send(command);
            return Ok(result);

        }

        [HttpGet("AppointmentGetById")]
        public async Task<ActionResult<GetByIdDTO>> AppointmentGetById(Guid id)
        {
            var query = new AppointmentGetByIdQuery()
            { 
                Id = id
            };

            var result = await this.mediator.Send(query);
            return Ok(result);

        }

        [HttpGet("GetAllAppointments")]
        public async Task<ActionResult<List<ListAppointmentDTO>>> GetAllAppointments()
        {
            var query = new GetAllAppointmentQuery();
           

            var result = await this.mediator.Send(query);
            return Ok(result);

        }

        [HttpGet("GetFilteredAppointment")]
        public async Task<ActionResult<List<Appointment>>> GetFilteredAppointment([FromQuery]FilterAppointmentDTO request)
        {
            var query = new AppointmentFilterQuery()
            {
                PatientId = request?.PatientId,
                DentalOfficeId = request?.DentalOfficeId,   
                DentistId = request?.DentistId, 
                StartDate = request?.StartDate,
                EndDate = request?.EndDate
            };

            var result = await this.mediator.Send(query);
            return Ok(result);
        }

        [HttpPost("UpdateStatusAppointment")]
        public async Task<ActionResult<string>> UpdateStatusAppointment([FromBody] UpdateAppointmentStatusDTO request)
        {
            var command = new UpdateStatusAppointmentCommand()
            {
                id = request.Id,
                Status = request.Status
            };

            var result = await mediator.Send(command);
            return Ok(result);
        }
    }
}
