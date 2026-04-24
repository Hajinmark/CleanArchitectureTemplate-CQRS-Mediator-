using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Utilities;
using CleanTeeth.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Application.Features.Users.CreateUser.Command
{
    public class UserCreateCommandHandler : IRequestHandler<UserCreateCommand, string>
    {
        private readonly IIdentityService repository;
        public UserCreateCommandHandler(IIdentityService repository)
        {
            this.repository = repository;
        }
        public async Task<string> Handle(UserCreateCommand request)
        {
            var dto = new UserCreateDTO()
            {
                Email = request.Email,
                Password = request.Password
            };

            return await repository.CreateUser(dto);
        }
    }
}
