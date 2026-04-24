using CleanTeeth.Application.Contracts.Repositories;
using CleanTeeth.Application.Features.Users.CreateUser.Command;
using CleanTeeth.Security.Models;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace CleanTeeth.Security.Repositories
{
    public class ApplicationUserRepository : IIdentityService
    {
        private readonly UserManager<User> userManager;
        public ApplicationUserRepository(UserManager<User> userManager)
        {
            this.userManager = userManager;        
        }

        public async Task<string> CreateUser(UserCreateDTO request)
        {
            try
            {
                var user = new User()
                {
                    UserName = request.Email,
                    Email = request.Email
                };

                var result = await userManager.CreateAsync(user, request.Password);
                
                if(!result.Succeeded)
                    throw new Exception(string.Join(",", result.Errors.Select(e => e.Description)));

                return "Successfully Created";
            }
            catch
            {
                throw;
            }
        }
    }
}
