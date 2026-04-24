using CleanTeeth.Application.Features.Users.CreateUser.Command;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Application.Contracts.Repositories
{
    public interface IIdentityService
    {
        Task<string> CreateUser(UserCreateDTO request);

    }
}
