using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Features.Users.CreateUser.Command;
using CleanTeeth.Application.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CleanTeeth.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserAccountController : ControllerBase
    {
        private readonly IMediator mediator;
        public UserAccountController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpPost("CreateUserAccount")]
        public async Task<ActionResult<string>> CreateUserAccount(UserCreateDTO request)
        {
            var command = new UserCreateCommand()
            {
                Email = request.Email,   
                Password = request.Password,    
            };

            return await mediator.Send(command);    

        }
    }
}
