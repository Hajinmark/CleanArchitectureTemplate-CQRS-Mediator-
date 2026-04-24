using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Application.Features.Users.CreateUser.Command
{
    public class UserCreateDTO
    {
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
    }
}
